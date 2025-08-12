namespace SandboxActiveMQ.Common;

public class ApiResponse(ApiMessage message, DateTime requestedAt, DateTime respondedAt)
{
    public ApiMessage Message { get; set; } = message;
    public DateTime RequestedAt { get; set; } = requestedAt;
    public DateTime RespondedAt { get; set; } = respondedAt;
}