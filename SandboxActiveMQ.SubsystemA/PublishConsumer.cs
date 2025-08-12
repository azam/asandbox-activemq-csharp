using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class PublishConsumer : IConsumer<ApiMessage>
{
    public async Task Consume(ConsumeContext<ApiMessage> context)
    {
        Console.WriteLine($"[publish-queue] Received message: CorrelationId: {context.CorrelationId} Name: {context.Message.Name} Num: {context.Message.Num}");
        await Task.Delay(2000);
    }
}
