namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record BorgerindsatsEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;