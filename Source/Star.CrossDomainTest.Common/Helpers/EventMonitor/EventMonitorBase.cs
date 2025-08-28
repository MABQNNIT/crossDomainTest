using System.Text.Json;
using System.Text.RegularExpressions;
using Star.Borgerindsats.DataAccess;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;

//THIS IS ONLY FOR TEMP PURPOSES
public interface IContainer
{
    Task<(string Stdout, string Stderr)> GetLogsAsync(bool timestampsEnabled);
    Task<byte[]> ReadFileAsync(string s);
    string Name { get; set; }
}

public class EventMonitorBase
{
    private readonly EventWaiter _eventWaiter;

    public EventMonitorBase(EventWaiter eventWaiter)
    {
        _eventWaiter = eventWaiter;
    }

    protected async Task WaitForAllEventsToComplete(PublishedEvent publishedEvent, IContainerEnvironment environment)
    {
        await foreach (var listeningContainer in ResolveListeningContainers(environment, publishedEvent))
        {
            await WaitForPublishedEvent(listeningContainer, environment, publishedEvent);
        }
    }

    protected async Task WaitForPublishedEvent(string containerName, IContainerEnvironment environment, PublishedEvent publishedEvent)
    {
        EventConsumedResult handle = await _eventWaiter.WaitForConsumedEventOfType(containerName, publishedEvent, 20000);

        await Console.Out.WriteLineAsync($"Interceptet event of type {publishedEvent.FullName} in container {containerName}. {handle.PublishedEvents.Count()} new events published");

        foreach (PublishedEvent @event in handle.PublishedEvents)
        {
            IEnumerable<string> listeningContainers = await ResolveListeningContainers(environment, @event).ToListAsync();

            await Console.Out.WriteLineAsync($"Published event of type {publishedEvent.FullName}. Listening containers: {string.Join(", ", listeningContainers)}");

            foreach (var listeningContainer in listeningContainers)
            {
                await WaitForPublishedEvent(listeningContainer, environment, @event);
            }
        }
    }

    protected async IAsyncEnumerable<string> ResolveListeningContainers(IContainerEnvironment environment, PublishedEvent @event)
    {
        await foreach (var logOutout in LogReader.GetLogs(environment.ActiveEnvironments))
        {
            if (logOutout.ContainerName.EndsWith("eventreceiver", StringComparison.InvariantCultureIgnoreCase))
            {
                if (logOutout.ContainerName == "jobsearch-borgerkomm-eventreceiver")
                {

                }

                IEnumerable<string> subscribedEvents = GetSubscribedEvents(logOutout);

                if (subscribedEvents.Contains(@event.FullName))
                {
                    yield return logOutout.ContainerName;
                }
            }
        }
    }

    private static IEnumerable<string> GetSubscribedEvents(LogOutput logOutput)
    {
        System.Text.RegularExpressions.Match match = Regex.Match(logOutput.Logs,
            @"Subscribing on the following event types: ([^""]+)", RegexOptions.Multiline);

        if (match.Success)
        {
            string text = match.Groups[1].Value;
            return text.Split(',').Select(x => x.Trim()).ToHashSet();
        }

        throw new NotSupportedException($"EventReceiver {logOutput.ContainerName} does not output subscribed event types");
    }

    private class DummyEvent
    {
        public string? EventMessageWay { get; set; }
        public EventMessage? EventMessage { get; set; }
    }

    private class EventMessage
    {
        public required Metadata Metadata { get; set; }
    }

    private class Metadata
    {
        public required Guid MessageId { get; set; }
        public required string MessageType { get; set; }
        public required Guid CorrelationId { get; set; }
        public required StarApplication PublisherApplication { get; set; }
    }

    protected IEnumerable<PublishedEvent> ExtractPublishedEvents(string logOutput, Guid? correlationId)
    {
        foreach (var line in logOutput.GetLines())
        {
            if (line.StartsWith("{"))
            {
                JsonDocument jsonDocument = JsonDocument.Parse(line);

                if (jsonDocument.RootElement.TryGetProperty("message", out JsonElement messageElement))
                {
                    string message = messageElement.ToString();
                    if (message.StartsWith("{"))
                    {
                        var eventMessage = JsonSerializer.Deserialize<DummyEvent>(message);

                        if (eventMessage?.EventMessageWay == "Publish" && eventMessage?.EventMessage is not null)
                        {
                            yield return new PublishedEvent(eventMessage.EventMessage.Metadata.MessageType, eventMessage.EventMessage.Metadata.MessageId, eventMessage.EventMessage.Metadata.CorrelationId, eventMessage.EventMessage.Metadata.PublisherApplication);
                        }
                    }
                }
            }

            //if (PublishedEventParser.TryParse(line, out PublishedEvent? publishedEvent) && publishedEvent is not null)
            //{
            //    if (!correlationId.HasValue || correlationId.Value == publishedEvent.CorrelationId)
            //    {
            //        yield return publishedEvent;
            //    }
            //}
        }
    }
}

