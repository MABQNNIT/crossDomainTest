using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using IContainer = DotNet.Testcontainers.Containers.IContainer;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, MsSqlContainer? Database, IContainer? EventReceiver);