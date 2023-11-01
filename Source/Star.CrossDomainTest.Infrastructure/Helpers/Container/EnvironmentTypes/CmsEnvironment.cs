namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record CmsEnvironment(WebAppContainer WebApp, MsSqlContainer Database) : IWebApp; //, IDatabase