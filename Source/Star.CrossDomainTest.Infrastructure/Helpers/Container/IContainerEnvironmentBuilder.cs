namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    IContainerEnvironmentBuilder WithTaxonomyAdmin();
    IContainerEnvironmentBuilder WithStarLoginUI();
    IContainerEnvironmentBuilder WithLss();
    IContainerEnvironmentBuilder WithMockServerWebHook(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerDawa(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerDfdg(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerJobnet(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerLegacy(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerAnkiroSearch(string scriptSubFolder);
    IContainerEnvironmentBuilder WithMockServerAnkiroManagement(string scriptSubFolder);
    IContainerEnvironmentBuilder WithJobnet();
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
    IContainerEnvironmentBuilder WithTaxonomy();
    IContainerEnvironmentBuilder WithStarLogin();
    Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup);
}