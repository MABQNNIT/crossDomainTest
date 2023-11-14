namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record LssEnvironment(string ImageVersion, WebAppContainer? WebApp) : IWebApp;