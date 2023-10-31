namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventPublishedResult : IActionCompletedResult
{
    public EventPublishedResult(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; }
}
