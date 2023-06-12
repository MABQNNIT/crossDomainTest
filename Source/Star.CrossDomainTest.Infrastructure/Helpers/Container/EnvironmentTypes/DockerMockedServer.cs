using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerMockedServer<T>(string Name, int ExternalHttpPort, int ExternalHttpsPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    public string ToDockerHttpEndpoint() => $"{Name}:{Constants.WireMockDefaultHttpPort}"; //should not include protocol as consumer app (LSS) expects this format
    public string ToDockerHttpsEndpoint() => $"{Name}:{Constants.WireMockDefaultHttpsPort}"; //should not include protocol as consumer app (LSS) expects this format
    public string ToLocalHttpEndpoint() => $"localhost:{ExternalHttpPort}";
}