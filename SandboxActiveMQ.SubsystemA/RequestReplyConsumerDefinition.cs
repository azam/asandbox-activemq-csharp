using MassTransit;
using SandboxActiveMQ.Common;

namespace SandboxActiveMQ.SubsystemA;

public class RequestReplyConsumerDefinition : ConsumerDefinition<RequestReplyConsumer>
{
    public RequestReplyConsumerDefinition()
    {
        EndpointName = "request-reply-queue";
        ConcurrentMessageLimit = 5;
    }

    protected override void ConfigureConsumer(
        IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<RequestReplyConsumer> consumerConfigurator,
        IRegistrationContext registrationContext)
    {
        // Override as needed
        endpointConfigurator.ConfigureConsumeTopology = false;
        endpointConfigurator.UseRawJsonDeserializer(isDefault: true);
        endpointConfigurator.UseRawJsonSerializer(isDefault: true);
    }
}
