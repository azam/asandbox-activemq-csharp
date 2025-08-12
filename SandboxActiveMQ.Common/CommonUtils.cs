using Microsoft.AspNetCore.Http;

namespace SandboxActiveMQ.Common;

public class CommonUtils
{
    public const string HTTP_HEADER_CORRELATION_ID = "X-Correlation-Id";
    public const string HTTP_HEADER_QUEUE_NAME = "X-Queue-Name";

    public static Guid GetCorrelationId(HttpContext httpContext) =>
            httpContext.Request.Headers.TryGetValue(HTTP_HEADER_CORRELATION_ID, out var value) &&
                       Guid.TryParse(value.FirstOrDefault(), out var parsedGuid)
                       ? parsedGuid
                       : Guid.NewGuid();

    public static string? TryGetQueueName(HttpContext httpContext) =>
            httpContext.Request.Headers.TryGetValue(HTTP_HEADER_QUEUE_NAME, out var value) &&
                       !String.IsNullOrWhiteSpace(value.FirstOrDefault()) ? value.FirstOrDefault()?.Trim() : null;
}
