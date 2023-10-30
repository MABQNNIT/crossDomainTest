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

    public async Task WaitForAllEventsToComplete(PublishedEvent publishedEvent, IContainerEnvironmentBuilder environment)
    {
        IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, publishedEvent);
        foreach (var listeningContainer in listeningContainers)
        {
            await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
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
            IEnumerable<string> subscribedEvents = await GetSubscribedEvents(eventReceiver);

            if (subscribedEvents.Contains(@event.FullName))
            {
                result.Add(eventReceiver);
            }
        }

        return result;
    }

    private static async Task<IEnumerable<string>> GetSubscribedEvents(EventReceiverContainer eventReceiverContainer)
    {
        var logs = await eventReceiverContainer.GetLogsAsync();
        System.Text.RegularExpressions.Match match = Regex.Match(logs.Stdout, @"Subscribing on the following event types: (.+)$", RegexOptions.Multiline);

        if (match.Success)
        {
            string text = match.Groups[1].Value;
            return text.Split(',').Select(x => x.Trim()).ToHashSet();
        }

        throw new NotSupportedException($"EventReceiver {eventReceiverContainer.Name} does not output subscribed event types");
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