using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerMockedServer<T>(string Name, int ExternalPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    private const int WireMockDefaultPort = 8080;
    public string ToDockerHttpEndpoint() => new($"{Name}:{WireMockDefaultPort}"); //should not include protocol as consumer app (LSS) expects this format
    public string ToLocalHttpEndpoint() => new($"localhost:{ExternalPort}");
}