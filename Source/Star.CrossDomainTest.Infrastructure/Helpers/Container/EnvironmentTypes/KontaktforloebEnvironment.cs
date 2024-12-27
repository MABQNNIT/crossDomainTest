namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record KontaktforloebEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;