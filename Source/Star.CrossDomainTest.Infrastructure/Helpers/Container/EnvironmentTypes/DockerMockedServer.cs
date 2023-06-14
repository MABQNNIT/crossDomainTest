using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerMockedServer<T>(string Name, int ExternalHttpPort, int ExternalHttpsPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    public string ToDockerHttpEndpoint(bool includeProtocol = true)
    {
        string protocol = includeProtocol ? "http://" : string.Empty;
        return $"{protocol}{Name}:{Constants.WireMockDefaultHttpPort}";
    }

    public string ToDockerHttpsEndpoint(bool includeProtocol = true)
    {
        string protocol = includeProtocol ? "https://" : string.Empty;
        return $"{protocol}{Name}:{Constants.WireMockDefaultHttpsPort}";
    }

    public string ToLocalHttpEndpoint() => $"http://localhost:{ExternalHttpPort}";
}