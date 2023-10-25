namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record JobnetEnvironment(string ImageVersion, WebAppContainer? WebApp, WebApiContainer? BackendForFrontend) : IBff;
}