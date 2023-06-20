using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiContainer : DockerContainer
{
    private readonly WebApiConfiguration _configuration;

    public WebApiContainer(WebApiConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string ToDockerHttpsEndpoint() => $"https://{_configuration.Name}:443/";
}