namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DataMonitorEnvironment(string ImageVersion, DatabaseContext? Database) : IDatabase;