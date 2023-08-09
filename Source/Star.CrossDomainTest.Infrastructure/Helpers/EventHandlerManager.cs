namespace Star.CrossDomainTest.Infrastructure.Helpers;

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

    private record Key(StarApplication Publisher, StarApplication Subscriber)
    {
        public override string ToString() => $"Publisher: {Publisher}, Subscriber: {Subscriber}";
    }
}