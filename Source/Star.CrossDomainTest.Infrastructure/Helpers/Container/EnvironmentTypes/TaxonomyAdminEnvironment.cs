namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyAdminEnvironment(string ImageVersion, WebAppContainer? WebApp, WebApiContainer? BackendForFrontend) : IBff, IWebApp;