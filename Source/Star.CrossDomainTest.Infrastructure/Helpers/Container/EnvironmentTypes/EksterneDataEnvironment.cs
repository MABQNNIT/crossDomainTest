using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(IContainer? WebApi, MsSqlContainer? Database, IContainer? EventPublisherBatchJob);