using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(IContainer? WebApi, MsSqlContainer? Database, IContainer? EventReceiver);