using Star.Foundation.WebApiCore.Helpers;
using System.Text.Json.Serialization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsLabels
{
    public string CallerComponentName { get; set; }

    [JsonPropertyName("host.os.full")]
    public string HostOsFull { get; set; }

    public string MessageTemplate { get; set; }

    public string Address { get; set; }

    public string EnvName { get; set; }

    public string ContentRoot { get; set; }

    public string Accept { get; set; }

    public string Authorization { get; set; }

    public string ConnectionId { get; set; }

    public string HttpRequestLog { get; set; }

    public string PathBase { get; set; }

    public string Protocol { get; set; }

    public string Traceparent { get; set; }

    [JsonPropertyName("x-activeOrganisation")]
    public string? XActiveOrganisation { get; set; }

    [JsonPropertyName("x-requestUserMetadata")]
    public string? XRequestUserMetadata { get; set; }

    public string Audience { get; set; }

    public string Authority { get; set; }

    [JsonPropertyName(CommonHttpHeaders.CorrelationIdHeader)]
    public string? CorrelationId { get; set; }
    
    [JsonPropertyName("x-requestId")]
    public string? IdempotentHeader { get; set; }

    public string AuthorizationHeader { get; set; }

    public string FirstEntityType { get; set; }

    public string OtherIndexProperties { get; set; }

    public string RedundantIndexProperties { get; set; }

    public string EntityType { get; set; }

    public string Property { get; set; }

    [JsonPropertyName("Body")]
    public string? Body { get; set; }

    [JsonPropertyName("Certificate")]
    public string? Certificate { get; set; }

    public string? MessageType { get; set; }
}

public class EcsActiveOrganisation
{
    [JsonPropertyName("organisationType")]
    public int OrganisationType { get; set; }
    
    [JsonPropertyName("organisationCode")]
    public string OrganisationCode { get; set; }
}

public class EcsRequestUserMetadata
{
    [JsonPropertyName("requestOrganisationStructure")]
    public EcsActiveOrganisation ActiveOrganisation { get; set; }

    [JsonPropertyName("requestUserStructure")]
    public EcsUserStructure UserStructure { get; set; }
}

public class EcsUserStructure
{
    [JsonPropertyName("requestUserType")]
    public int UserType { get; set; }

    [JsonPropertyName("userFullName")]
    public string UserFullName { get; set; }

    [JsonPropertyName("userIdentifier")]
    public string UserIdentifier { get; set; }

}