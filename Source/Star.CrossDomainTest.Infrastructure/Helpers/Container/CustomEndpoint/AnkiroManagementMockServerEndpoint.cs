using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AnkiroManagementMockServerEndpoint : CustomMockServerEndpoint
{
    public AnkiroManagementMockServerEndpoint(string key, [CallerMemberName] string callerName = "") : base("ankiro-management-" + callerName, key)
    {
    }

    public override string ResponseExtension => ".xml";

    public override string ServiceName => "Ankiro/Management";

    public string GetEndpoint() => new($"{ToDockerHttpEndpoint()}Services/ManagementWebService.svc");
}