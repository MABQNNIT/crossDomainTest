using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

public sealed class EventReceiverConfiguration : ContainerConfiguration
{
    public StarApplication? PublisherApplication { get; }

    public EventReceiverConfiguration(StarApplication? publisherApplication = null)
    {
        PublisherApplication = publisherApplication;
    }

    public EventReceiverConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public EventReceiverConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public EventReceiverConfiguration(EventReceiverConfiguration resourceConfiguration)
        : this(new EventReceiverConfiguration(), resourceConfiguration)
    {
    }

    public EventReceiverConfiguration(EventReceiverConfiguration oldValue, EventReceiverConfiguration newValue)
        : base(oldValue, newValue)
    {
        PublisherApplication = BuildConfiguration.Combine(oldValue.PublisherApplication, newValue.PublisherApplication);
    }
}