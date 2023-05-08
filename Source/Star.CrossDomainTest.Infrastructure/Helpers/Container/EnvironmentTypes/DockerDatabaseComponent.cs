using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record DockerDatabaseComponent(IContainer Container, string ContainerName, string DatabaseName);