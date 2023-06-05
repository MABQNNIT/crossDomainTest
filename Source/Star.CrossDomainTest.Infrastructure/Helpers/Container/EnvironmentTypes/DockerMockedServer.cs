using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerMockedServer<T>(string Name, int ExternalPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    private const int WireMockDefaultHttpPort = 8080;
    private const int WireMockDefaultHttpsPort = 8443;
    public string ToDockerHttpEndpoint() => $"{Name}:{WireMockDefaultHttpPort}"; //should not include protocol as consumer app (LSS) expects this format
    public string ToDockerHttpsEndpoint() => $"{Name}:{WireMockDefaultHttpsPort}"; //should not include protocol as consumer app (LSS) expects this format
    public string ToLocalHttpEndpoint() => $"localhost:{ExternalPort}";
}