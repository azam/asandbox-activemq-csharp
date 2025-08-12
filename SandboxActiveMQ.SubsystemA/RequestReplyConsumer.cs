using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class RequestReplyConsumer : IConsumer<ApiMessage>
{
    public async Task Consume(ConsumeContext<ApiMessage> context)
    {
        Console.WriteLine($"[request-reply-queue] Received message: CorrelationId: {context.CorrelationId} Name: {context.Message.Name} Num: {context.Message.Num}");
        await Task.Delay(2000);
        await context.RespondAsync(new ApiMessage("[ACK]" + context.Message.Name, context.Message.Num + 100));
    }
}
