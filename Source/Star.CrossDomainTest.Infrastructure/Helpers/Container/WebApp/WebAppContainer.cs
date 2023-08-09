using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

public sealed class WebAppContainer : DockerContainer
{
    private readonly WebAppConfiguration _configuration;

    public WebAppContainer(WebAppConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string ToDockerHttpsEndpoint() => $"https://{_configuration.Name}:443/";
}