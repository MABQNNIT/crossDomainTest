using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(string ImageVersion, WebApiContainer? WebApi, MsSqlContainer? Database)
{
}