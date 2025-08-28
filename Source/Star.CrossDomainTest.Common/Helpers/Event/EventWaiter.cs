using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.Foundation.Framework.EventBroker.Events;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Event;

public class EventWaiter
{
    public EventWaiter(ILogger<EventWaiter> logger)
    {
        _logger = logger;
    }

    private static readonly Regex EventConsumeStartedRegex = new(@"Event consume started: (\{.+\})", RegexOptions.Compiled);
    private static readonly Regex EventConsumeIgnoredRegex = new(@"Event of type (\S+) with messageId (\S+) ignored due to no listening event handlers", RegexOptions.Compiled);
    private static readonly Regex EventConsumeEndedRegex = new(@"Event consume completed: (\{.+\})", RegexOptions.Compiled);
    private static readonly Regex EventConsumeFailedPattern = new(@"Event consume failed: (\{.+\}), (.+)$", RegexOptions.Compiled);
    private readonly ILogger<EventWaiter> _logger;

    public async Task<EventConsumedResult> WaitForConsumedEventOfType(string containerName, PublishedEvent publishedEvent, int timeoutInMilliseconds)
    {
        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);
        List<PublishedEvent> publishedEvents = new List<PublishedEvent>();
        bool inProgress = false;

        while (true)
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"{containerName} did not receive an event within the specified timeout of '{timeoutInMilliseconds}' milliseconds";
                throw new TimeoutException(message);
            }

            await Task.Delay(100);

            var logOutput = await LogReader.GetLogs(containerName);
            var logLines = logOutput.Logs.GetLines();

            _logger.LogInformation("Searching for consumed event of type {type} in {container} from {publisher}. {contentLength}", publishedEvent.FullName, containerName, publishedEvent.PublisherApplication.ToString(), logOutput.Logs.Length);

            foreach (string line in logLines)
            {
                if (HasMessageBeenIgnored(line, publishedEvent.MessageId))
                {
                    return new EventConsumedResult(Enumerable.Empty<PublishedEvent>());
                }

                if (HasMessageConsumptionStarted(line, publishedEvent.MessageId))
                {
                    //TODO: Quick fix
                    return new EventConsumedResult(publishedEvents);

                    //publishedEvents.Add(newPublishedEvent!);


                    inProgress = true;
                }

                if (inProgress)
                {
                    if (HasMessageConsumptionCompletedSuccessfully(line, publishedEvent.MessageId))
                    {
                        return new EventConsumedResult(publishedEvents);
                    }

                    if (HasNewEventBeenPublished(line, out PublishedEvent? newPublishedEvent))
                    {
                        publishedEvents.Add(newPublishedEvent!);
                    }

                    if (HasMessageConsumptionFailed(line, publishedEvent.MessageId, out string? errorMessage))
                    {
                        throw new EventConsumeFailedException(publishedEvent, errorMessage, containerName);
                    }
                }
            }
        }
    }

    private bool HasMessageBeenIgnored(string line, Guid messageId)
    {
        var match = EventConsumeIgnoredRegex.Match(line);
        if (match.Success)
        {
            bool isIgnored = match.Groups[2].Value.Equals(messageId.ToString(), StringComparison.InvariantCultureIgnoreCase);
            if (isIgnored)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasNewEventBeenPublished(string line, out PublishedEvent? publishedEvent)
    {
        return PublishedEventParser.TryParse(line, out publishedEvent);
    }

    private bool HasMessageConsumptionStarted(string line, Guid messageId)
    {
        if (line.StartsWith("{"))
        {
            JsonDocument jsonDocument = JsonDocument.Parse(line);

            if (jsonDocument.RootElement.TryGetProperty("message", out JsonElement messageElement))
            {
                string message = messageElement.ToString();
                if (message.StartsWith("{"))
                {
                    var eventMessage = JsonSerializer.Deserialize<LogEntry>(message);

                    if (eventMessage?.EventMessageWay == "Subscribe" && eventMessage?.EventMessage is not null)
                    {
                        return eventMessage?.EventMessage.Metadata.MessageId == messageId;
                    }
                }
            }
        }


        //var match = EventConsumeStartedRegex.Match(line);
        //if (match.Success)
        //{
        //    string json = match.Groups[1].Value;
        //    EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");
        //    return metadata.MessageId == messageId;
        //}

        return false;
    }

    private class LogEntry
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


    private bool HasMessageConsumptionCompletedSuccessfully(string line, Guid messageId)
    {
        System.Text.RegularExpressions.Match match = EventConsumeEndedRegex.Match(line);
        if (match.Success)
        {
            string json = match.Groups[1].Value;
            EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");
            if (metadata.MessageId == messageId)
            {
                return true;
            }
        }

        return false;
    }

    private bool HasMessageConsumptionFailed(string line, Guid messageId, out string errorMessage)
    {
        errorMessage = string.Empty;
        System.Text.RegularExpressions.Match match = EventConsumeFailedPattern.Match(line);
        if (match.Success)
        {
            string json = match.Groups[1].Value;
            EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");

            if (metadata.MessageId == messageId)
            {
                errorMessage = match.Groups[2].Value;
                return true;
            }
        }

        return false;
    }
}