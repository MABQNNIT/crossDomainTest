namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record MatchEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;