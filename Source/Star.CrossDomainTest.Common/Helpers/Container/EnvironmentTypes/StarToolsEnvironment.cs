namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record StarToolsEnvironment(DatabaseContext Database) : IDatabase;
