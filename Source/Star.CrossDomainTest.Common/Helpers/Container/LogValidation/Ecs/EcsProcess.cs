using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsProcess
{
    public string Name { get; set; }

    public int Pid { get; set; }

    [JsonPropertyName("thread.id")]
    public int ThreadId { get; set; }

    [JsonPropertyName("thread.name")]
    public string ThreadName { get; set; }

    public string Title { get; set; }
}