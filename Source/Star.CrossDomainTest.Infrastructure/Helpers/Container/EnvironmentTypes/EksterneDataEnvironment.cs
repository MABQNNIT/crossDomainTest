using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, IContainer? WebApi, MsSqlContainer? Database, IContainer? EventPublisherBatchJob);