using System.Text.Json.Serialization;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsMetadata
{
    public EcsEventId? EventId { get; set; }

    public string KeyId { get; set; }

    public List<object> ClientAgent { get; set; }

    public List<string> AuthorizationHeader { get; set; }

    [JsonPropertyName(CommonHttpHeaders.CorrelationIdHeader)]
    public string? CorrelationId { get; set; }
}