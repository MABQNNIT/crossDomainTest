using DotNet.Testcontainers.Images;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

public sealed class EventReceiverContainerBuilder : ContainerBuilder<EventReceiverContainerBuilder, EventReceiverContainer, EventReceiverConfiguration>
{
    public EventReceiverContainerBuilder()
        : this(new EventReceiverConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    protected override EventReceiverContainerBuilder Init()
    {
        return base.Init().WithImagePullPolicy(imagePullPolicy: PullPolicy.Always);
    }

    private EventReceiverContainerBuilder(EventReceiverConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    protected override EventReceiverConfiguration DockerResourceConfiguration { get; }

    public override EventReceiverContainer Build()
    {
        Validate();
        return new EventReceiverContainer(DockerResourceConfiguration, TestcontainersSettings.Logger);
    }

    protected override EventReceiverContainerBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
    }

    protected override EventReceiverContainerBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
    }

    protected override EventReceiverContainerBuilder Merge(EventReceiverConfiguration oldValue, EventReceiverConfiguration newValue)
    {
        return new EventReceiverContainerBuilder(new EventReceiverConfiguration(oldValue, newValue));
    }
}