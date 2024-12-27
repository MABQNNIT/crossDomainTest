using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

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
            var (stdout, stderr) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);

            throw new NotImplementedException();
            var logLines = new List<string>();
                //stdout.GetLines().Concat(stderr.GetLines()).ToList();

            _logger.LogInformation("Searching for consumed event of type {type} in {container} from {publisher}. {contentLength}", publishedEvent.FullName, container.Name, publishedEvent.PublisherApplication.ToString(), stdout.Length);

            foreach (string line in logLines)
            {
                if (HasMessageBeenIgnored(line, publishedEvent.MessageId))
                {
                    return new EventConsumedResult(Enumerable.Empty<PublishedEvent>());
                }

                if (HasMessageConsumptionStarted(line, publishedEvent.MessageId))
                {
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
                        throw new EventConsumeFailedException(publishedEvent, errorMessage, container.Name);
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
        var match = EventConsumeStartedRegex.Match(line);
        if (match.Success)
        {
            string json = match.Groups[1].Value;
            EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");
            return metadata.MessageId == messageId;
        }

        return false;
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