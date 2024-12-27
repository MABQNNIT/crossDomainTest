namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record VisiteringOgStatusEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;