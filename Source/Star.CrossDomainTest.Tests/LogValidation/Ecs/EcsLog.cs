using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Tests.LogValidation.Ecs;

public class EcsLog
{
    [JsonPropertyName("logger")]
    public string Logger { get; set; }
}