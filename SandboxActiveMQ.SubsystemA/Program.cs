using System.Net.Mime;
using DotNetEnv;
using MassTransit;
using SandboxActiveMQ.Common;
using SandboxActiveMQ.SubsystemA;

Env.TraversePath().Load();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMassTransit(x =>
{
    x.UsingActiveMq((ctx, cfg) =>
    {
        cfg.Host(
            Environment.GetEnvironmentVariable("ACTIVEMQ_HOST") ?? "localhost",
            int.Parse(Environment.GetEnvironmentVariable("ACTIVEMQ_PORT") ?? "61616"),
            h =>
            {
                h.Username(Environment.GetEnvironmentVariable("ACTIVEMQ_USERNAME"));
                h.Password(Environment.GetEnvironmentVariable("ACTIVEMQ_PASSWORD"));
            });
        cfg.UseTimeout(timeout =>
        {
            timeout.Timeout = TimeSpan.FromSeconds(5);
        });
        cfg.EnableArtemisCompatibility();
        cfg.DefaultContentType = new ContentType(MediaTypeNames.Application.Json);
        cfg.UseRawJsonDeserializer(isDefault: true);
        cfg.UseRawJsonSerializer(isDefault: true);
        cfg.ConfigureEndpoints(ctx);
    });
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("subsystem-a", false));
    x.AddConsumer<PublishConsumer, PublishConsumerDefinition>();
    x.AddConsumer<SendConsumer, SendConsumerDefinition>();
    x.AddConsumer<RequestReplyConsumer, RequestReplyConsumerDefinition>();
});
builder.Services.AddOptions<MassTransitHostOptions>()
    .Configure(options =>
    {
        options.WaitUntilStarted = true;
        options.StartTimeout = TimeSpan.FromSeconds(10);
        options.StopTimeout = TimeSpan.FromSeconds(10);
        options.ConsumerStopTimeout = TimeSpan.FromSeconds(10);
    });
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
    options.SerializerOptions.DictionaryKeyPolicy = null;
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

var app = builder.Build();

app.MapGet("/", () => "OK");

app.MapPost(
    "/publish",
    async (
        ApiRequest req,
        IPublishEndpoint endpoint,
        HttpContext httpContext
    ) =>
    {
        var correlationId = CommonUtils.GetCorrelationId(httpContext);
        var queueName = CommonUtils.TryGetQueueName(httpContext) ?? "publish-queue";
        await endpoint.Publish(req.Message, context =>
        {
            context.DestinationAddress = new Uri($"queue:{queueName}");
            context.CorrelationId = correlationId;
        });
        httpContext.Response.Headers.Append(CommonUtils.HTTP_HEADER_CORRELATION_ID, correlationId.ToString());
        return Results.Ok(new ApiResponse(req.Message, req.RequestedAt, DateTime.UtcNow));
    });

app.MapPost(
    "/send",
    async (
        ApiRequest req,
        ISendEndpointProvider endpoint,
        HttpContext httpContext
    ) =>
    {
        var correlationId = CommonUtils.GetCorrelationId(httpContext);
        var queueName = CommonUtils.TryGetQueueName(httpContext) ?? "send-queue";
        await (await endpoint.GetSendEndpoint(new Uri($"queue:{queueName}"))).Send(req.Message, context =>
        {
            // context.DestinationAddress = new Uri($"queue:{queueName}");
            context.CorrelationId = correlationId;
        });
        httpContext.Response.Headers.Append(CommonUtils.HTTP_HEADER_CORRELATION_ID, correlationId.ToString());
        return Results.Ok(new ApiResponse(req.Message, req.RequestedAt, DateTime.UtcNow));
    });

app.MapPost(
    "/request-reply",
    async (
        ApiRequest req,
        IRequestClient<ApiMessage> requestClient,
        HttpContext httpContext
    ) =>
    {
        var correlationId = CommonUtils.GetCorrelationId(httpContext);
        var queueName = CommonUtils.TryGetQueueName(httpContext) ?? "request-reply-queue";
        var res = await requestClient.GetResponse<ApiMessage>(req.Message, cb =>
        {
            cb.UseExecute(ctx =>
            {
                ctx.DestinationAddress = new Uri($"queue:{queueName}");
                ctx.CorrelationId = correlationId;
            });
        });
        httpContext.Response.Headers.Append(CommonUtils.HTTP_HEADER_CORRELATION_ID, correlationId.ToString());
        return Results.Ok(new ApiResponse(res.Message, req.RequestedAt, DateTime.UtcNow));
    });

await app.RunAsync();
