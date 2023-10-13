namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventPublishedResult : IActionCompletedResult
{
    private readonly IEventMonitor _eventMonitor;
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly string _text;

    public EventPublishedResult(IEventMonitor eventMonitor, Guid correlationId, IContainerEnvironmentBuilder environment, string text)
    {
        _eventMonitor = eventMonitor;
        CorrelationId = correlationId;
        _environment = environment;
        _text = text;
    }

    public Guid CorrelationId { get; }
    public EventMetadata EventMetadata { get; }

    public async Task WaitForAllEventsToComplete()
    {
        await _eventMonitor.WaitForAllEventsToComplete(_text, _environment, CorrelationId);
    }
}
