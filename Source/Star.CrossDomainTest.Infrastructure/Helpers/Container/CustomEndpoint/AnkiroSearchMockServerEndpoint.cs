using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AnkiroSearchMockServerEndpoint : CustomMockServerEndpoint
{
    public AnkiroSearchMockServerEndpoint(string key, [CallerMemberName] string callerName = "") : base("ankiro-search-" + callerName, key)
    {
    }

    public override string ResponseExtension => ".xml";

    public override string ServiceName => "Ankiro/Search";

    public string GetEndpoint() => new($"{ToDockerHttpEndpoint()}Services/SearchWebService.svc");
}