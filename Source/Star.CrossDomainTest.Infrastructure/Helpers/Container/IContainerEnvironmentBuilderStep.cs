using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilderStep
{
    IContainerEnvironmentBuilderStep WithProfileData();
    IContainerEnvironmentBuilderStep WithJobSearchDb();
    IContainerEnvironmentBuilderStep WithJobSearchWebApi();
    IContainerEnvironmentBuilderStep WithJobSearchEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithEksternkommunikationDb();
    IContainerEnvironmentBuilderStep WithEksternkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithEksternkommunikationEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithBorgerkommunikationDb();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusDb();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusWebApi();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithKontaktforloebDb();
    IContainerEnvironmentBuilderStep WithKontaktforloebWebApi();
    IContainerEnvironmentBuilderStep WithKontaktforloebEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithBorgerindsatsDb();
    IContainerEnvironmentBuilderStep WithBorgerindsatsWebApi();
    IContainerEnvironmentBuilderStep WithBorgerindsatsEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsDb();
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsWebApi();
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithMatchDb();
    IContainerEnvironmentBuilderStep WithMatchWebApi();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingDb();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingWebApi();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingEventReceiver(StarApplication publisherApplication);
    IContainerEnvironmentBuilderStep WithStagingDwh();
    IContainerEnvironmentBuilderStep WithRabbitMq();
    IContainerEnvironmentBuilderStep WithTaxonomyDb();
    IContainerEnvironmentBuilderStep WithTaxonomyWebApi();
    IContainerEnvironmentBuilderStep WithIdentityServer();
    IContainerEnvironmentBuilderStep WithIdentityServerDb();
    IContainerEnvironmentBuilderStep WithAuthAccessDb();
    IContainerEnvironmentBuilderStep WithAuthAccess();
    IContainerEnvironmentBuilderStep WithApiGateway();
    IContainerEnvironmentBuilderStep WithLss();
    IContainerEnvironmentBuilderStep WithLssForSit();
    IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerDfdg(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerJobnet(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerLegacy(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder);
    IContainerEnvironmentBuilder Build();
}