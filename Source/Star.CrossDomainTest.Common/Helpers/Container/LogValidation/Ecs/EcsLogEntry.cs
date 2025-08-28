using System.Text.Json;
using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsLogEntry
{
    [JsonPropertyName("@timestamp")]
    public DateTime Timestamp { get; set; }

    public EcsAgent Agent { get; set; }

    [JsonPropertyName("ecs.version")]
    public string EcsVersion { get; set; }

    public EcsEvent Event { get; set; }

    public EcsHost Host { get; set; }

    public EcsLabels Labels { get; set; }

    public EcsLog Log { get; set; }

    [JsonPropertyName("log.level")]
    public string LogLevel { get; set; }

    public string Message { get; set; }

    // Sometimes the message is an object, but mostly a string, and JsonSerializer
    // does not allow the property name to be used twice, so manually it is
    [JsonIgnore]
    public EcsMessage? EcsMessage
    {
        get
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return Message.StartsWith('{') 
                ? JsonSerializer.Deserialize<EcsMessage?>(Message, options)
                : null;
        }
    }

    public EcsProcess Process { get; set; }

    public EcsService Service { get; set; }

    public EcsUser User { get; set; }

    public EcsMetadata? Metadata { get; set; }

    public EcsClient Client { get; set; }

    public EcsHttp Http { get; set; }

    public EcsServer Server { get; set; }

    public EcsUrl Url { get; set; }
}