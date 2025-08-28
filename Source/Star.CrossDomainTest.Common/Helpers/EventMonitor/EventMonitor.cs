using Star.Borgerindsats.DataAccess;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

public class EventMonitor : EventMonitorBase, IEventMonitor
{
    private readonly EventWaiter _eventWaiter;

    public EventMonitor(EventWaiter eventWaiter) : base(eventWaiter)
    {
        _eventWaiter = eventWaiter;
    }

    public Task<IEventMonitorScope> StartScope(IContainerEnvironment environment)
    {
        return EventMonitorScope.Start(_eventWaiter, environment);
    }

    public async Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironment environment, Guid correlationId, bool waitForEventsToComplete)
    {
        if (!waitForEventsToComplete)
        {
            //this 'backdoor' allows us to skip waiting for events to complete which is useful for some corner scenarioes
            return;
        }
        IEnumerable<PublishedEvent> publishedEvents = ExtractPublishedEvents(logOutput, correlationId).ToList();

        foreach (var publishedEvent in publishedEvents)
        {
            IEnumerable<string> listeningContainers = await ResolveListeningContainers(environment, publishedEvent).ToListAsync();

            //await Console.Out.WriteLineAsync($"Published event of type {publishedEvent.FullName}. Listening containers: {string.Join(", ", listeningContainers.Select(x => x.Name))}");

            foreach (var listeningContainer in listeningContainers)
            {
                await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
            }
        }
    }
}