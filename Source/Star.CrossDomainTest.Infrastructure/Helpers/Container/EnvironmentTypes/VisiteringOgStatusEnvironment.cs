using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record VisiteringOgStatusEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, IContainer? EventReceiverDFDG, IContainer? EventReceiverBorgerkomm, IContainer? EventReceiverEksterneData);
}