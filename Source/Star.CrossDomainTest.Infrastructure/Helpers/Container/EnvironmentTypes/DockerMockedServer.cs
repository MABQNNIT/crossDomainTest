using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerMockedServer<T>(string Name, int ExternalPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    private const int WireMockDefaultPort = 8080;
    public string ToDockerHttpEndpoint() => new($"http://{Name}:{WireMockDefaultPort}/");
    public string ToLocalHttpEndpoint() => new($"http://localhost:{ExternalPort}/");
}