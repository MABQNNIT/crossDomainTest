namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(DatabaseContext? Database) : IWebApi, IDatabase;