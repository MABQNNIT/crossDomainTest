using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsLog
{
    [JsonPropertyName("logger")]
    public string Logger { get; set; }
}