using Star.Borgerindsats.ClientApi.Shared;

namespace Star.CrossDomainTest.Tests;

public class FieldsWithUserAccessInfo : LogEntry.FieldsClass, ICanValidate
{
    public FieldsWithUserAccessInfo(string sourceContext, string version, string applicationName, string environmentName, string machineName, string userName, string os, int processId,
        string processName, int threadId) : base(sourceContext, version, applicationName, environmentName, machineName, userName, os, processId, processName, threadId)
    {
    }

    public string CertificateId { get; init; }
    public string UserId { get; init; }
    public string Identity { get; init; }
    public string CorrelationId { get; init; }

    public string Timestamp { get; init; }

    public string IpAddress { get; init; }

    public RequestUserMetadataDto RequestUserMetadata { get; init; }

    public int StatusCode { get; init; } // AccessGranted

    public string StarErrorCodes { get; init; }


    public bool IsValid => UserIdentificationExists()
                           && !string.IsNullOrWhiteSpace(CorrelationId)
                           && !string.IsNullOrWhiteSpace(Timestamp)
                           && !string.IsNullOrWhiteSpace(IpAddress)
                           && !string.IsNullOrWhiteSpace(StarErrorCodes)
                           && StatusCode != default;

    public bool UserIdentificationExists()
    {
        return !string.IsNullOrWhiteSpace(CertificateId)
               && !string.IsNullOrWhiteSpace(UserId)
               && !string.IsNullOrWhiteSpace(Identity);
    }
}