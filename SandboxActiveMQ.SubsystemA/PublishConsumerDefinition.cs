using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class PublishConsumerDefinition : ConsumerDefinition<PublishConsumer>
{
    public PublishConsumerDefinition()
    {
        EndpointName = "publish-queue";
        ConcurrentMessageLimit = 5;
    }

    protected override void ConfigureConsumer(
        IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<PublishConsumer> consumerConfigurator,
        IRegistrationContext registrationContext)
    {
        // Override as needed
        endpointConfigurator.ConfigureConsumeTopology = false;
        endpointConfigurator.UseRawJsonDeserializer(isDefault: true);
        endpointConfigurator.UseRawJsonSerializer(isDefault: true);
    }
}
