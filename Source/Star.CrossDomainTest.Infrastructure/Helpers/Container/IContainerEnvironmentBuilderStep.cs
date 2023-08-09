using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilderStep
{
    IContainerEnvironmentBuilderStep WithProfileData();
    IContainerEnvironmentBuilderStep WithJobSearchDb();
    IContainerEnvironmentBuilderStep WithJobSearchWebApi();
    IContainerEnvironmentBuilderStep WithJobSearchEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithEksternkommunikationDb();
    IContainerEnvironmentBuilderStep WithEksternkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithEksternkommunikationEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithEksternkommunikationFromFoundationEventReceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationDb();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusDb();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusWebApi();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithKontaktforloebDb();
    IContainerEnvironmentBuilderStep WithKontaktforloebWebApi();
    IContainerEnvironmentBuilderStep WithKontaktforloebEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithBorgerindsatsDb();
    IContainerEnvironmentBuilderStep WithBorgerindsatsWebApi();
    IContainerEnvironmentBuilderStep WithBorgerindsatsEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsDb();
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsWebApi();
    IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithMatchDb();
    IContainerEnvironmentBuilderStep WithMatchWebApi();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingDb();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingWebApi();
    IContainerEnvironmentBuilderStep WithYdelsesudstillingEventReceiver(params StarApplication[] publisherApplications);
    IContainerEnvironmentBuilderStep WithStagingDwh();
    IContainerEnvironmentBuilderStep WithRabbitMq();
    IContainerEnvironmentBuilderStep WithTaxonomyAdmin();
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