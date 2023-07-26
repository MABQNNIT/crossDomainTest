using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record YdelsesudstillingEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, IContainer? EventReceiverBorgerkomm, IContainer? EventReceiverVisiteringOgStatus, IContainer? EventReceiverEksterneData, IContainer? EventReceiverTaxonomy);
}