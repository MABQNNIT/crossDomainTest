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

    public EcsProcess Process { get; set; }

    public EcsService Service { get; set; }

    public EcsUser User { get; set; }

    public EcsMetadata Metadata { get; set; }

    public EcsClient Client { get; set; }

    public EcsHttp Http { get; set; }

    public EcsServer Server { get; set; }

    public EcsUrl Url { get; set; }
}