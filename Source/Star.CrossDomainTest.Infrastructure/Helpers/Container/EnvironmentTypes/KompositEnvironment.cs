namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record KompositEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;