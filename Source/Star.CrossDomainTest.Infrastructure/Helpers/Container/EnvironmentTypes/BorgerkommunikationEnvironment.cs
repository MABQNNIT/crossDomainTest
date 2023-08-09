using Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record BorgerkommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, EventReceiverContainer? EventReceiverBorgerindsats, EventReceiverContainer? EventReceiverVisiteringOgStatus, EventReceiverContainer? EventReceiverEksterneData);
}