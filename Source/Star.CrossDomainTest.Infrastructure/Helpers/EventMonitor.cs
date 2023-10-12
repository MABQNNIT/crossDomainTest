using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventMonitor : IEventMonitor
{
    private readonly EventWaiter _eventWaiter;

    public EventMonitor(EventWaiter eventWaiter)
    {
        _eventWaiter = eventWaiter;
    }

    public async Task WaitForAllEventsToComplete(string logOutput, IContainerEnvironmentBuilder environment, Guid correlationId)
    {
        IEnumerable<PublishedEvent> publishedEvents = ExtractPublishedEvents(logOutput, correlationId).ToList();

        foreach (var publishedEvent in publishedEvents)
        {
            IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, publishedEvent);
            foreach (var listeningContainer in listeningContainers)
            {
                await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
            }
        }
    }

    public async Task WaitForAllEventsToComplete(IContainer container, IContainerEnvironmentBuilder environment, Guid correlationId)
    {
        (string Stdout, string Stderr) logs = await container.GetLogsAsync();
        await WaitForAllEventsToComplete(logs.Stdout, environment, correlationId);
    }

    private async Task WaitForPublishedEvent(IContainer container, IContainerEnvironmentBuilder environment, PublishedEvent publishedEvent)
    {
        EventConsumedResult handle = await _eventWaiter.WaitForConsumedEventOfType(container, publishedEvent, 20000);

        foreach (PublishedEvent @event in handle.PublishedEvents)
        {
            IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, @event);
            foreach (var listeningContainer in listeningContainers)
            {
                await WaitForPublishedEvent(listeningContainer, environment, @event);
            }
        }
    }

    private async Task<IEnumerable<IContainer>> ResolveListeningContainers(IContainerEnvironmentBuilder environment, PublishedEvent @event)
    {
        IEnumerable<EventReceiverContainer> eventReceivers = environment.GetEnvironments()
            .SelectMany(x => x.GetEventReceiverContainers())
            .Where(x => x is not null)
            .ToList()!;

        List<EventReceiverContainer> result = new List<EventReceiverContainer>();

        foreach (var eventReceiver in eventReceivers)
        {
            var logs = await eventReceiver.GetLogsAsync();

            var subscribedEvents = GetSubscribedEvents(logs.Stdout);

            if (subscribedEvents.Contains(@event.FullName))
            {
                result.Add(eventReceiver);
            }
        }

        return result;

        if (@event.FullName.StartsWith("Star.Foundation.Events."))
        {
            return eventReceivers.Where(x => x.Name.Contains("eksternkommunikation-foundation-eventreceiver"));
        }

        if (@event.FullName.StartsWith("Star.EksternKommunikation.Events.Security."))
        {
            return eventReceivers.Where(x => x.Name.Contains("eksternkommunikation-dfdg-eventreceiver"));
        }

        return eventReceivers
            .Where(x => x!.PublisherApplication.In(@event.PublisherApplication))
            .ToList()!;
    }

    private static IEnumerable<string> GetSubscribedEvents(string logOutput)
    {
        System.Text.RegularExpressions.Match match = Regex.Match(logOutput, @"Subscribing on the following event types: (.+)$", RegexOptions.Multiline);

        if (match.Success)
        {
            string text = match.Groups[1].Value;
            return text.Split(',').Select(x => x.Trim()).ToHashSet();
        }

        return Enumerable.Empty<string>();
    }

    private IEnumerable<PublishedEvent> ExtractPublishedEvents(string stdout, Guid correlationId)
    {
        foreach (var line in stdout.GetLines())
        {
            if (PublishedEventParser.TryParse(line, out PublishedEvent? publishedEvent) && publishedEvent is not null && publishedEvent.CorrelationId == correlationId)
            {
                yield return publishedEvent;
            }
        }
    }
}