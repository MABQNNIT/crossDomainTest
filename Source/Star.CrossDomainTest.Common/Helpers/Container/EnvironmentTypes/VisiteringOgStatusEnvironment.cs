namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record VisiteringOgStatusEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;