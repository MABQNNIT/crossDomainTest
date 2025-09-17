using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Common.Helpers.Container.LogValidation.Ecs;

public class EcsHttp
{
    [JsonPropertyName("request.id")]
    public string? RequestId { get; set; }

    [JsonPropertyName("request.method")]
    public string? RequestMethod { get; set; }
}