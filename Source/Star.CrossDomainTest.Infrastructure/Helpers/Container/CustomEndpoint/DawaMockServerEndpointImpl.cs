using System;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class DawaMockServerEndpointImpl : CustomMockServerEndpoint
{
    public DawaMockServerEndpointImpl(string key, [CallerMemberName] string callerName = "") : base("Dawa_" + callerName, key)
    {

    }

    public Uri GetEndpoint() => new Uri($"{ToDockerHttpEndpoint()}postnumre?landpostnumre");
}