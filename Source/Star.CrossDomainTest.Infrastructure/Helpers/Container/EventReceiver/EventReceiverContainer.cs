namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

public sealed class EventReceiverContainer : DockerContainer
{
    private readonly EventReceiverConfiguration _configuration;
    public ILogFileReader LogFileReader => new LogFileReader(this, _configuration.Environments);

    public EventReceiverContainer(EventReceiverConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public StarApplication PublisherApplication => _configuration.PublisherApplication!.Value;
}