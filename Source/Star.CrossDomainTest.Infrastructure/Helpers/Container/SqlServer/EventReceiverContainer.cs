using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class EventReceiverContainer : DockerContainer
{
    private readonly EventReceiverConfiguration _configuration;

    public EventReceiverContainer(EventReceiverConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public StarApplication PublisherApplication => _configuration.PublisherApplication!.Value;
}