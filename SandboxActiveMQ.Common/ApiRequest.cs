namespace SandboxActiveMQ.Common;

public class ApiRequest(ApiMessage message, DateTime requestedAt)
{
    public ApiMessage Message { get; set; } = message;
    public DateTime RequestedAt { get; set; } = requestedAt;
}