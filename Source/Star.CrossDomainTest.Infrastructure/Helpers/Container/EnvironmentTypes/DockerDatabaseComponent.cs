namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerDatabaseComponent(string Name, int ExternalPort, string DatabaseName);