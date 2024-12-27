namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record VirksomhedsIndsatsEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;