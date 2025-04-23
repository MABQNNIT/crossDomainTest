//using DotNet.Testcontainers.Images;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

//public sealed class EventReceiverContainerBuilder : ContainerBuilder<EventReceiverContainerBuilder, EventReceiverContainer, EventReceiverConfiguration>
//{
//    public EventReceiverContainerBuilder()
//        : this(new EventReceiverConfiguration())
//    {
//        DockerResourceConfiguration = Init().DockerResourceConfiguration;
//    }

//    protected override EventReceiverContainerBuilder Init()
//    {
//        return base.Init()
//            .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
//            .WithLogger(StarLogger.Instance);
//    }

//    private EventReceiverContainerBuilder(EventReceiverConfiguration resourceConfiguration)
//        : base(resourceConfiguration)
//    {
//        DockerResourceConfiguration = resourceConfiguration;
//    }

//    protected override EventReceiverConfiguration DockerResourceConfiguration { get; }

//    public override EventReceiverContainer Build()
//    {
//        Validate();
//        return new EventReceiverContainer(DockerResourceConfiguration);
//    }

//    protected override EventReceiverContainerBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
//    }

//    protected override EventReceiverContainerBuilder Clone(IContainerConfiguration resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
//    }

//    protected override EventReceiverContainerBuilder Merge(EventReceiverConfiguration oldValue, EventReceiverConfiguration newValue)
//    {
//        return new EventReceiverContainerBuilder(new EventReceiverConfiguration(oldValue, newValue));
//    }
//}