using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiContainer : DockerContainer
{
    private readonly WebApiConfiguration _configuration;
    public ILogReader LogReader => new ConsoleLogReader(this, _configuration.Environments);

    public WebApiContainer(WebApiConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string ToDockerHttpsEndpoint() => $"https://{_configuration.Name}/";
    public string ToDockerHttpEndpoint() => $"http://{_configuration.Name}/";
    public string ToDockerHttpEndpoint(int port) => $"http://{_configuration.Name}:{port}/";
}