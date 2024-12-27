namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record StarLoginUiEnvironment(string ImageVersion, WebAppContainer? WebApp, WebApiContainer? BackendForFrontend) : IBff, IWebApp;