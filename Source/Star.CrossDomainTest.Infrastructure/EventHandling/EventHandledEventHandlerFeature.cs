using Star.Foundation.EventCore;
using Star.Foundation.EventCore.EventReplay;

namespace Star.CrossDomainTest.Infrastructure.EventHandling;

public class EventHandledEvent : IEvent
{
    public IReplayStrategy GetReplayStrategy()
    {
        return new AlwaysReplayStrategy();
    }
}