namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiContainer : DockerContainer
{
    private readonly WebApiConfiguration _configuration;
    public ILogFileReader LogFileReader => new LogFileReader(this, _configuration.Environments);

    public WebApiContainer(WebApiConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string ToDockerHttpsEndpoint() => $"https://{_configuration.Name}/";

    public string ToDockerExternalHttpsEndpoint() => $"https://star.localhost:{_configuration.PortBindings.Single().Value}/";
}