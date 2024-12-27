namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record IdentityServerEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IWebApi, IDatabase;