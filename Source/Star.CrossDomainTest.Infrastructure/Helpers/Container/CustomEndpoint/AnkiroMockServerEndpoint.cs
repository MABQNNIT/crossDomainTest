using System;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AnkiroMockServerEndpoint : CustomMockServerEndpoint
{
    public AnkiroMockServerEndpoint(string key, [CallerMemberName] string callerName = "") : base("Ankiro_" + callerName, key)
    {
    }

    public override string ResponseExtension => ".xml";

    public override string ServiceName => "Ankiro";

    public Uri GetEndpoint() => new($"{ToDockerHttpEndpoint()}Services/ManagementWebService.svc");
}