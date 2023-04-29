using System;
using System.Threading;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public abstract class CustomMockServerEndpoint : ICustomMockServerEndpoint
{
    private static int _port = 9000;
    public string ContainerName { get; }
    public int Port { get; }
    public string Key { get; }
    public virtual string ResponseExtension => ".json";
    public abstract string ServiceName { get; }

    protected CustomMockServerEndpoint(string containerName, string key)
    {
        ContainerName = containerName.ToLower();
        Interlocked.Increment(ref _port);
        Port = _port;
        Key = key;
    }

    public string ToDockerHttpEndpoint() => new($"http://{ContainerName}:{Port}/");
    public string ToLocalHttpEndpoint() => new($"http://localhost:{Port}/");
}