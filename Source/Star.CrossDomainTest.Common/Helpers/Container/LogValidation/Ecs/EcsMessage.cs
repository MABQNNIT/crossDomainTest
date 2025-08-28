using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsMessage
{
    public string? Endpoint { get; set; }
    public string? HttpMethod { get; set; }
    public int? ExecutionTime { get; set; }
    [JsonPropertyName("ActiveOrganisationHeader")]
    public EcsActiveOrganisation ActiveOrganisation { get; set; }
    public EcsRequestUserMetadata RequestUserMetadata { get; set; }
    public string? RequestBody { get; set; }
    public int ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}
