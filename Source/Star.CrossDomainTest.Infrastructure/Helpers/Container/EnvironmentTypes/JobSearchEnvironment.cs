using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(IContainer? WebApi, IDBContainer? Database, IContainer? EventReceiver);