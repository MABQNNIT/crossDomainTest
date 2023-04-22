using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public record CustomMockServerEndpoint(string ContainerName, int Port, string MappingFilePath, string ResponsePath)
{
    public Uri ToDockerHttpEndpoint() => new($"http://{ContainerName}:{Port}");
    public Uri ToLocalHttpEndpoint() => new($"http://localhost:{Port}");
}