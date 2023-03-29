using Star.Foundation.EventCore;
using Star.Foundation.EventCore.EventReplay;
using Star.Foundation.Framework.Cqs;
using Star.Foundation.Framework.EventBroker.Events;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.EventHandling
{
    public class EventHandledEvent : IEvent
    {
        public IReplayStrategy GetReplayStrategy()
        {
            return new AlwaysReplayStrategy();
        }
    }

    //public class Handler : IEventHandlerFeature<JobcentertilknytningOpdateretEvent>
    //{
    //    private readonly IEventReceiverWaitHandle _eventReceiverWaitHandle;

    //    public Handler(IEventReceiverWaitHandle eventReceiverWaitHandle)
    //    {
    //        _eventReceiverWaitHandle = eventReceiverWaitHandle;
    //    }

    //    public Task Execute(EventMessage<JobcentertilknytningOpdateretEvent> @event)
    //    {
    //        _eventReceiverWaitHandle.Set(StarApplication.JobSearch, StarApplication.DFDG);
    //        return Task.CompletedTask;
    //    }
    //}

    internal class EventHandledEventHandlerFeature : IEventHandlerFeature<EventHandledEvent>
    {
        public Task Execute(EventMessage<EventHandledEvent> @event)
        {
            throw new NotImplementedException();
        }
    }
}
