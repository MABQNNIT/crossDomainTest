namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    IContainerEnvironmentBuilder WithStagingDwh();
    IContainerEnvironmentBuilder WithRabbitMq();
    IContainerEnvironmentBuilder WithTaxonomyAdmin();
    IContainerEnvironmentBuilder WithTaxonomyDb();
    IContainerEnvironmentBuilder WithTaxonomyWebApi();
    IContainerEnvironmentBuilder WithIdentityServer();
    IContainerEnvironmentBuilder WithStarLoginCertificateOidc();
    IContainerEnvironmentBuilder WithStarLoginUI();
    IContainerEnvironmentBuilder WithStarLoginCertificateOidcDb();
    IContainerEnvironmentBuilder WithIdentityServerDb();
    IContainerEnvironmentBuilder WithAuthAccessDb();
    IContainerEnvironmentBuilder WithAuthAccess();
    IContainerEnvironmentBuilder WithApiGateway();
    IContainerEnvironmentBuilder WithLss();
    IContainerEnvironmentBuilder WithMockServerWebHook(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerDawa(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerDfdg(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerJobnet(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerLegacy(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerAnkiroSearch(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerAnkiroManagement(string scriptSubFolder);
    IContainerEnvironmentBuilder WithIdentityServerDbSeeder();
    IContainerEnvironmentBuilder WithEksterneDataEventPublisher();
    IContainerEnvironmentBuilder WithJobnet();
    Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup);
    IContainerEnvironmentBuilder WithRedis();
    IContainerEnvironmentBuilder WithJobSearch();
    IContainerEnvironmentBuilder WithEksterneData();
    IContainerEnvironmentBuilder WithBorgerkommunikation();
    IContainerEnvironmentBuilder WithBorgerindsats();
    IContainerEnvironmentBuilder WithVisiteringOgStatus();
    IContainerEnvironmentBuilder WithKontaktforloeb();
    IContainerEnvironmentBuilder WithEksternKommunikation();
    IContainerEnvironmentBuilder WithYdelsesudstilling();
    IContainerEnvironmentBuilder WithVirksomhedsindsats();
    IContainerEnvironmentBuilder WithMatch();
    IContainerEnvironmentBuilder WithKomposit();
}