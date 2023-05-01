using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class EventHandlerManager
    {
        private readonly Dictionary<Key, Func<Task>> _eventHandlers = new();
        private readonly List<Key> _unhandledEvents = new();

        public void AddEventHandler(StarApplication publisher, StarApplication subscriber, Func<Task> func)
        {
            Key key = new Key(publisher, subscriber);

            _unhandledEvents.Add(key);
            _eventHandlers.Add(key, func);
        }

        public Exception? Exception { get; set; }

        public async Task InvokeEventHandler(StarApplication publisher, StarApplication subscriber)
        {
            Key key = new Key(publisher, subscriber);
            if (_eventHandlers.TryGetValue(key, out var handler))
            {
                try
                {
                    await handler.Invoke();
                    _unhandledEvents.RemoveFirst(x => x.Equals(key));
                }
                catch (Exception ex)
                {
                    Exception = ex;
                }
            }
        }

        public async Task WaitForAllEventHandlers(double timeoutInMilliseconds)
        {
            DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);
            while (_unhandledEvents.Any())
            {
                if (Exception != null)
                {
                    throw Exception;
                }

                if (DateTime.Now > expiryTime)
                {
                    string message = $"The following events were not handled within the specified timeout: {Environment.NewLine}{string.Join(Environment.NewLine, _unhandledEvents)}";
                    throw new TimeoutException(message);
                }

                await Task.Delay(100);
            }
        }

        private record Key(StarApplication Publisher, StarApplication Subscriber)
        {
            public override string ToString() => $"Publisher: {Publisher}, Subscriber: {Subscriber}";
        }
    }
}