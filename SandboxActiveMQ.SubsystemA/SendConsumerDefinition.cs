using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class SendConsumerDefinition : ConsumerDefinition<SendConsumer>
{
    public SendConsumerDefinition()
    {
        EndpointName = "send-queue";
        ConcurrentMessageLimit = 5;
    }

    protected override void ConfigureConsumer(
        IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<SendConsumer> consumerConfigurator,
        IRegistrationContext registrationContext)
    {
        // Override as needed
        endpointConfigurator.ConfigureConsumeTopology = false;
        endpointConfigurator.UseRawJsonDeserializer(isDefault: true);
        endpointConfigurator.UseRawJsonSerializer(isDefault: true);
    }
}
