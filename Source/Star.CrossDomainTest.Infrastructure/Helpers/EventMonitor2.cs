namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class EventMonitor2 : IEventMonitor2
{
    private readonly EventWaiter _eventWaiter;

    public EventMonitor2(EventWaiter eventWaiter)
    {
        _eventWaiter = eventWaiter;
    }

    //public ValueTask DisposeAsync()
    //{
    //    throw new NotImplementedException();
    //}

    public async Task<IEventMonitorScope> Start(IContainerEnvironmentBuilder environment)
    {
        Dictionary<string, string> logs = new Dictionary<string, string>();

        foreach (var container in environment.Containers)
        {
            var logOutput = await container.GetLogsAsync();
            logs.Add(container.Name, logOutput.Stdout);
        }

        return new EventMonitorScope(_eventWaiter, logs, environment);
    }
}

public interface IEventMonitorScope
{
    Task WaitForAllEventsToComplete();
}

internal class EventMonitorScope : IEventMonitorScope
{
    private readonly EventWaiter _eventWaiter;
    private readonly Dictionary<string, string> _logs;
    private readonly IContainerEnvironmentBuilder _environment;

    public EventMonitorScope(EventWaiter eventWaiter, Dictionary<string, string> logs, IContainerEnvironmentBuilder environment)
    {
        _eventWaiter = eventWaiter;
        _logs = logs;
        _environment = environment;
    }

    public async Task WaitForAllEventsToComplete()
    {
        await foreach (PublishedEvent publishedEvent in GetPublishedEvents())
        {
            await WaitForAllEventsToComplete(publishedEvent, _environment);
        }
    }

    private async Task WaitForAllEventsToComplete(PublishedEvent publishedEvent, IContainerEnvironmentBuilder environment)
    {
        IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, publishedEvent);
        foreach (var listeningContainer in listeningContainers)
        {
            await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
        }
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

    private async IAsyncEnumerable<PublishedEvent> GetPublishedEvents()
    {
        foreach (var container in _environment.Containers)
        {
            var logOutput = await container.GetLogsAsync();

            string previousLogOutput = _logs[container.Name];
            if (logOutput.Stdout.Length > previousLogOutput.Length)
            {
                string diff = logOutput.Stdout.Substring(previousLogOutput.Length);
                var publishedEvents = ExtractPublishedEvents(diff);

                foreach (var publishedEvent in publishedEvents)
                {
                    yield return publishedEvent;
                }
            }
        }
    }

    private IEnumerable<PublishedEvent> ExtractPublishedEvents(string stdout)
    {
        foreach (var line in stdout.GetLines())
        {
            if (PublishedEventParser.TryParse(line, out PublishedEvent? publishedEvent) && publishedEvent is not null)
            {
                yield return publishedEvent;
            }
        }
    }
}