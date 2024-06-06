using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

public sealed class EventReceiverContainer : DockerContainer
{
    private readonly EventReceiverConfiguration _configuration;
    public ILogReader LogFileReader => new LogFileReader(this, _configuration.Environments);

    public EventReceiverContainer(EventReceiverConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }
}