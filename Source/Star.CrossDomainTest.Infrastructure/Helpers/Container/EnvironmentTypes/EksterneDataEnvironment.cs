using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(IContainer? WebApi, DockerDatabaseComponent? Database, IContainer? EventPublisherBatchJob);