using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyAdminEnvironment(string ImageVersion, WebAppContainer? Ui, WebApiContainer? BackendForFrontend);