using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class SendConsumer : IConsumer<ApiMessage>
{
    public async Task Consume(ConsumeContext<ApiMessage> context)
    {
        Console.WriteLine($"[send-queue] Received message: CorrelationId: {context.CorrelationId} Name: {context.Message.Name} Num: {context.Message.Num}");
        await Task.Delay(2000);
    }
}
