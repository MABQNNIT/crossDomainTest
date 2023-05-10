using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using IContainer = DotNet.Testcontainers.Containers.IContainer;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(string ImageVersion, IContainer? WebApi, MsSqlContainer? Database, IContainer? EventReceiver);