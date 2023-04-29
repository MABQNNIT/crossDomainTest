using System;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class DawaMockServerEndpoint : CustomMockServerEndpoint
{
    public DawaMockServerEndpoint(string key, [CallerMemberName] string callerName = "") : base("Dawa_" + callerName, key)
    {
    }
    public override string ServiceName => "Dawa";
    public string GetEndpoint() => new($"{ToDockerHttpEndpoint()}postnumre?landpostnumre");
}