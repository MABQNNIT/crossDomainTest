namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilderStep
{
    IContainerEnvironmentBuilderStep WithProfileData();
    IContainerEnvironmentBuilderStep WithJobSearchDb();
    IContainerEnvironmentBuilderStep WithJobSearchWebApi();
    IContainerEnvironmentBuilderStep WithJobSearchEventReceiver();
    IContainerEnvironmentBuilderStep WithEksternkommunikationDb();
    IContainerEnvironmentBuilderStep WithEksternkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithEksternkommunikationEventReceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationDb();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationBorgerindsatsEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationVisiteringOgStatusEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationEksterneDataEventreceiver();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusDb();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusWebApi();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusEksterneDataEventreceiver();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusDFDGEventreceiver();
    IContainerEnvironmentBuilderStep WithVisiteringOgStatusBorgerkommEventreceiver();
    IContainerEnvironmentBuilderStep WithKontaktforloebDb();
    IContainerEnvironmentBuilderStep WithKontaktforloebWebApi();
    IContainerEnvironmentBuilderStep WithKontaktforloebBorgerkommEventreceiver();
    IContainerEnvironmentBuilderStep WithKontaktforloebVisiteringOgStatusEventreceiver();
    IContainerEnvironmentBuilderStep WithKontaktforloebEksterneDataEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerindsatsDb();
    IContainerEnvironmentBuilderStep WithBorgerindsatsWebApi();
    IContainerEnvironmentBuilderStep WithBorgerindsatsBorgerkommEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerindsatsVisiteringOgStatusEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerindsatsEksterneDataEventreceiver();
    IContainerEnvironmentBuilderStep WithStagingDwh();
    IContainerEnvironmentBuilderStep WithRabbitMq();
    IContainerEnvironmentBuilderStep WithTaxonomyDb();
    IContainerEnvironmentBuilderStep WithTaxonomyWebApi();
    IContainerEnvironmentBuilderStep WithIDS();
    IContainerEnvironmentBuilderStep WithIDSDb();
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