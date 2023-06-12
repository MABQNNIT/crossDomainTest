using System.Linq;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiContainer : DockerContainer
{
    private WebApiConfiguration _configuration;
    public WebApiContainer(WebApiConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string ToDockerHttpsEndpoint()
    {
        return $"https://{_configuration.Name}:{_configuration.PortBindings.Single().Value}"; //use single here as we don't expect WebApis to be exposed on other that https.
    }
}