using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record BorgerkommunikationEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, IContainer? EventReceiverBorgerindsats, IContainer? EventReceiverVisiteringOgStatus, IContainer? EventReceiverEksterneData);
}