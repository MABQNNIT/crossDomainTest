namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilderStep
{
    IContainerEnvironmentBuilderStep WithProfileData();
    IContainerEnvironmentBuilderStep WithJobSearchDb();
    IContainerEnvironmentBuilderStep WithJobSearchWebApi();
    IContainerEnvironmentBuilderStep WithJobSearchEventReceiver();
    IContainerEnvironmentBuilderStep WithEksternKommunikationDb();
    IContainerEnvironmentBuilderStep WithEksternKommunikationWebApi();
    IContainerEnvironmentBuilderStep WithEksternKommunikationEventReceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationDb();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationWebApi();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationBorgerindsatsEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationVisiteringOgStatusEventreceiver();
    IContainerEnvironmentBuilderStep WithBorgerkommunikationEksterneDataEventreceiver();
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