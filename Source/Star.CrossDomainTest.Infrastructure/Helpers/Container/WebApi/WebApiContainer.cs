using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiContainer : DockerContainer
{
    public WebApiContainer(WebApiConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
    }
}