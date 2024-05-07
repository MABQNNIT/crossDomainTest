using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Event;

internal class EventWaiter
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

    public async Task<EventConsumedResult> WaitForConsumedEventOfType(IContainer container, PublishedEvent publishedEvent, int timeoutInMilliseconds)
    {
        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);
        List<PublishedEvent> publishedEvents = new List<PublishedEvent>();
        bool inProgress = false;

        while (true)
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"{container.Name} did not receive an event within the specified timeout of '{timeoutInMilliseconds}' milliseconds";
                throw new TimeoutException(message);
            }

            await Task.Delay(100);
            var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);

            List<LogEntry> logEntries = LogParser.Parse(stdout).ToList();

            _logger.LogInformation("Searching for consumed event of type {type} in {container} from {publisher}. {contentLength}", publishedEvent.FullName, container.Name, publishedEvent.PublisherApplication.ToString(), stdout.Length);

            foreach (var logEntry in logEntries)
            {
                if (HasMessageBeenIgnored(logEntry, publishedEvent.MessageId))
                {
                    return new EventConsumedResult(Enumerable.Empty<PublishedEvent>());
                }

                if (HasMessageConsumptionStarted(logEntry, publishedEvent.MessageId))
                {
                    inProgress = true;
                }

                if (inProgress)
                {
                    if (HasMessageConsumptionCompletedSuccessfully(logEntry, publishedEvent.MessageId))
                    {
                        return new EventConsumedResult(publishedEvents);
                    }

                    if (HasNewEventBeenPublished(logEntry, out PublishedEvent? newPublishedEvent))
                    {
                        publishedEvents.Add(newPublishedEvent!);
                    }

                    if (HasMessageConsumptionFailed(logEntry, publishedEvent.MessageId, out string? errorMessage))
                    {
                        throw new EventConsumeFailedException(publishedEvent, errorMessage, container.Name);
                    }
                }
            }
        }
    }

    private bool HasMessageBeenIgnored(LogEntry logEntry, Guid messageId)
    {
        foreach (var line in logEntry.Message.GetLines())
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
        }

        return false;
    }

    private static bool HasNewEventBeenPublished(LogEntry logEntry, out PublishedEvent? publishedEvent)
    {
        publishedEvent = null;
        string[] lines = logEntry.Message.GetLines();

        if (lines.Length < 2)
        {
            return false;
        }

        return PublishedEventParser.TryParse(lines[1], out publishedEvent);
    }

    private bool HasMessageConsumptionStarted(LogEntry logEntry, Guid messageId)
    {
        foreach (var line in logEntry.Message.GetLines())
        {
            var match = EventConsumeStartedRegex.Match(line);
            if (match.Success)
            {
                string json = match.Groups[1].Value;
                EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");
                return metadata.MessageId == messageId;
            }
        }

        return false;
    }

    private bool HasMessageConsumptionCompletedSuccessfully(LogEntry logEntry, Guid messageId)
    {
        foreach (var line in logEntry.Message.GetLines())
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
        }

        return false;
    }

    private bool HasMessageConsumptionFailed(LogEntry logEntry, Guid messageId, out string errorMessage)
    {
        errorMessage = string.Empty;
        string[] lines = logEntry.Message.GetLines();

        foreach (var line in lines)
        {
            System.Text.RegularExpressions.Match match = EventConsumeFailedPattern.Match(line);
            if (match.Success)
            {
                string json = match.Groups[1].Value;
                EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");

                if (metadata.MessageId == messageId)
                {
                    errorMessage = match.Groups[2].Value + Environment.NewLine + string.Join(Environment.NewLine, lines);
                    return true;
                }
            }
        }

        return false;
    }
}