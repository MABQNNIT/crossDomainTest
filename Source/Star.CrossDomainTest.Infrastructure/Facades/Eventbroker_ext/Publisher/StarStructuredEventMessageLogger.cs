using Star.Foundation.EventCore;
using Star.Foundation.Framework.Logging;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;

internal class StarStructuredEventMessageLogger : IEventMessageLogger
{
    private readonly ILogger<StarStructuredEventMessageLogger> _structuredLogger;

    public StarStructuredEventMessageLogger(ILogger<StarStructuredEventMessageLogger> structuredLogger)
    {
        _structuredLogger = structuredLogger;
    }

    public void LogEventMessage<TEvent>(EventMessageWay eventMessageWay, EventMessage<TEvent> eventMessage)
        where TEvent : class, IEvent
    {
        _structuredLogger.LogInformation("Message: {Way}: {@Message}", eventMessageWay, eventMessage);
    }

    public void LogException<TEvent>(EventMessageWay eventMessageWay, EventMessage<TEvent> eventMessage, Exception exception) where TEvent : class, IEvent
    {
        _structuredLogger.LogError(exception, "Exception on message: {Way}: {@Message}", eventMessageWay, eventMessage);
    }

    void IEventMessageLogger.LogEventProcessTime<TEvent>(TimeSpan duration, EventMessage<TEvent> eventMessage)
    {
        _structuredLogger.LogInformation("Message: {Duration}: {@Message}", (int)duration.TotalMilliseconds, eventMessage);
    }
}
