namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

public sealed class WebAppContainer : DockerContainer
{
    private readonly WebAppConfiguration _configuration;

    public WebAppContainer(WebAppConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    //public string ToDockerExternalHttpsEndpoint() => $"https://{_configuration.Name}:{_configuration.PortBindings.Single().Value}/";
    public string ToDockerExternalHttpsEndpoint() => $"https://star.localhost:{_configuration.PortBindings.Single().Value}/";
    public string ToDockerExternalHttpEndpoint() => $"http://star.localhost:{_configuration.PortBindings.Single().Value}/";
}