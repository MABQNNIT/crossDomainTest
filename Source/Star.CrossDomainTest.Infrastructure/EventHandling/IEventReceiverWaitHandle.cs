using Star.Foundation.CrossDomainTestFramework.EventHandling;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.EventHandling
{
    public interface IEventReceiverWaitHandle
    {
        void Wait(StarApplication subscriber, StarApplication publisher);
        void HandleEventHandlerExecuted(object? sender, EventHandlerExecutedEventArgs args);
    }
}