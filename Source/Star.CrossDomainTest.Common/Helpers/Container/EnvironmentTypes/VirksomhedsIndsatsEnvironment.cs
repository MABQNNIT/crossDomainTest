namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record VirksomhedsIndsatsEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;