using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiver);