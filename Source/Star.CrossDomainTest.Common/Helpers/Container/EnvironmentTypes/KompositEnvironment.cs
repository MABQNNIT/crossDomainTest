namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record KompositEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;