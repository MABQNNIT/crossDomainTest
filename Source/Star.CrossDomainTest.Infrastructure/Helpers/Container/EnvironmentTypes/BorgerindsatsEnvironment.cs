namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record BorgerindsatsEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;