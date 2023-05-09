using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksternKommunikationEnvironment(IContainer? WebApi, MsSqlContainer? Database, IContainer? EventReceiver);