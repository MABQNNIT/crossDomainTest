using Star.Foundation.EventCore;
using Star.Foundation.EventCore.EventReplay;
using Star.Foundation.Framework.Cqs;
using Star.Foundation.Framework.EventBroker.Events;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.EventHandling;

public class EventHandledEvent : IEvent
{
    public IReplayStrategy GetReplayStrategy()
    {
        return new AlwaysReplayStrategy();
    }
}