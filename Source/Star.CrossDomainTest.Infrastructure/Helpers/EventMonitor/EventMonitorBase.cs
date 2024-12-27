using Star.CrossDomainTest.Infrastructure.Helpers.Event;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

//THIS IS ONLY FOR TEMP PURPOSES
public interface IContainer
{
    Task<(string Stdout,string Stderr)> GetLogsAsync(bool timestampsEnabled);
    Task<byte[]> ReadFileAsync(string s);
    string Name { get; set; }
}

internal class EventMonitorBase
{
    private readonly EventWaiter _eventWaiter;

    public EventMonitorBase(EventWaiter eventWaiter)
    {
        _eventWaiter = eventWaiter;
    }

    protected async Task WaitForAllEventsToComplete(PublishedEvent publishedEvent, IContainerEnvironment environment)
    {
        //IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, publishedEvent);
        //foreach (var listeningContainer in listeningContainers)
        //{
        //    await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
        //}
    }

    protected async Task WaitForPublishedEvent(IContainer container, IContainerEnvironment environment, PublishedEvent publishedEvent)
    {
        throw new NotImplementedException();
        //EventConsumedResult handle = await _eventWaiter.WaitForConsumedEventOfType(container, publishedEvent, 20000);

        //await Console.Out.WriteLineAsync($"Interceptet event of type {publishedEvent.FullName} in container {container.Name}. {handle.PublishedEvents.Count()} new events published");

        //foreach (PublishedEvent @event in handle.PublishedEvents)
        //{
        //    IEnumerable<IContainer> listeningContainers = await ResolveListeningContainers(environment, @event);

        //    await Console.Out.WriteLineAsync($"Published event of type {publishedEvent.FullName}. Listening containers: {string.Join(", ", listeningContainers.Select(x => x.Name))}");

        //    foreach (var listeningContainer in listeningContainers)
        //    {
        //        await WaitForPublishedEvent(listeningContainer, environment, @event);
        //    }
        //}
    }

    protected async Task<IEnumerable<IContainer>> ResolveListeningContainers(IContainerEnvironment environment, PublishedEvent @event)
    {
        throw new NotImplementedException();
        //IEnumerable<EventReceiverContainer> eventReceivers = environment.GetBusinessDomains()
        //    .SelectMany(x => x.GetEventReceiverContainers())
        //    .Where(x => x is not null)
        //    .Where(x => x.State == TestcontainersStates.Running)
        //    .ToList()!;

        //List<EventReceiverContainer> result = new List<EventReceiverContainer>();

        //foreach (var eventReceiver in eventReceivers)
        //{
        //    IEnumerable<string> subscribedEvents = await GetSubscribedEvents(eventReceiver);

        //    if (subscribedEvents.Contains(@event.FullName))
        //    {
        //        result.Add(eventReceiver);
        //    }
        //}

        //return result;
    }

    //private static async Task<IEnumerable<string>> GetSubscribedEvents(EventReceiverContainer eventReceiverContainer)
    //{
    //    throw new NotImplementedException();
    //    var logs = await eventReceiverContainer.GetLogsAsync();
    //    System.Text.RegularExpressions.Match match = Regex.Match(logs.Stdout, @"Subscribing on the following event types: (.+)$", RegexOptions.Multiline);

    //    if (match.Success)
    //    {
    //        string text = match.Groups[1].Value;
    //        return text.Split(',').Select(x => x.Trim()).ToHashSet();
    //    }

    //    throw new NotSupportedException($"EventReceiver {eventReceiverContainer.Name} does not output subscribed event types");
    //}

    protected IEnumerable<PublishedEvent> ExtractPublishedEvents(string logOutput, Guid? correlationId)
    {
        foreach (var line in logOutput.GetLines())
        {
            if (PublishedEventParser.TryParse(line, out PublishedEvent? publishedEvent) && publishedEvent is not null)
            {
                if (!correlationId.HasValue || correlationId.Value == publishedEvent.CorrelationId)
                {
                    yield return publishedEvent;
                }
            }
        }
    }
}
