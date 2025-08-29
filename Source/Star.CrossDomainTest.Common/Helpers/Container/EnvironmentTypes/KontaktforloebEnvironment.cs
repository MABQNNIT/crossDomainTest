namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record KontaktforloebEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;