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
    IContainerEnvironmentBuilderStep WithStagingDwh();
    IContainerEnvironmentBuilderStep WithRabbitMq();
    IContainerEnvironmentBuilderStep WithLss();
    IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAmportal(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerSsoService(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder);
    IContainerEnvironmentBuilder Build();
}