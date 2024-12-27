namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record MatchEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;