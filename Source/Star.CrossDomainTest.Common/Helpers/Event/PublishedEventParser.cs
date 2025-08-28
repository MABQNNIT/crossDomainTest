using System.Text.Json;
using System.Text.RegularExpressions;
using Star.Foundation.Framework.EventBroker.Events;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Event;

public static class PublishedEventParser
{
    private static readonly Regex Regex = new(@"Event published: (\{.+\})", RegexOptions.Compiled);

    public static bool TryParse(string line, out PublishedEvent? publishedEvent)
    {
        System.Text.RegularExpressions.Match match = Regex.Match(line);
        if (!match.Success)
        {
            publishedEvent = null;
            return false;
        }
        string json = match.Groups[1].Value;
        EventMetadata metadata = JsonSerializer.Deserialize<EventMetadata>(json) ?? throw new Exception("Unable to deserialize");
        publishedEvent = new PublishedEvent(metadata.MessageType, metadata.MessageId, metadata.CorrelationId, metadata.PublisherApplication);

        return true;
    }
}
