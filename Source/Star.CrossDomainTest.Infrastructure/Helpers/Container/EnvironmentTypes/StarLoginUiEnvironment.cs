namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record StarLoginUiEnvironment(string ImageVersion, WebAppContainer? WebApp, WebApiContainer? BackendForFrontend) : IBff, IWebApp
    {
        public string ToDockerExternalHttpsEndpoint(int port) => $"https://star.localhost:{port}";
        public string ToDockerExternalHttpEndpoint(int port) => $"http://star.localhost:{port}";

    }

}
