namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(DatabaseContext Database) : IWebApi, IDatabase;