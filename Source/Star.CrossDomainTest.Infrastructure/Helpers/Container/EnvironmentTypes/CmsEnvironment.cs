namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record CmsEnvironment(WebApiContainer Cms, MsSqlContainer CmsDatabase);