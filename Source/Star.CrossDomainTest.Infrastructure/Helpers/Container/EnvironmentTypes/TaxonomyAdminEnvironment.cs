namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyAdminEnvironment(string ImageVersion, WebAppContainer? Ui, WebApiContainer? BackendForFrontend) : IBff;