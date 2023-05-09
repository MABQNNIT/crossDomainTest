using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(IContainer? WebApi, MsSqlContainer? Database, IContainer? EventPublisherBatchJob);