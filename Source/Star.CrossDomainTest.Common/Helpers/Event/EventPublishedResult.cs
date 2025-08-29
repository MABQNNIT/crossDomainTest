using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Common.Helpers.Event;

public class EventPublishedResult : IActionCompletedResult
{
    public EventPublishedResult(Guid correlationId)
    {
        CorrelationId = correlationId;
    }

    public Guid CorrelationId { get; }
}
