using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; }
    DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; }
    DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; }
    DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; }
    DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; }
    DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; }
    DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; }
    JobSearchEnvironment JobSearch { get; }
    TaxonomyEnvironment Taxonomy { get; }
    TaxonomyAdminEnvironment TaxonomyAdmin { get; }
    EksterneDataEnvironment EksterneData { get; }
    EksternKommunikationEnvironment EksternKommunikation { get; }
    BorgerkommunikationEnvironment Borgerkommunikation { get; }
    VisiteringOgStatusEnvironment VisiteringOgStatus { get; }
    KontaktforloebEnvironment Kontaktforloeb { get; }
    BorgerindsatsEnvironment Borgerindsats { get; }
    VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; }
    MatchEnvironment Match { get; }
    YdelsesudstillingEnvironment Ydelsesudstilling { get; }
    WebAppContainer? Lss { get; }
    JobnetEnvironment? JobnetApp { get; }
    ApiGatewayEnvironment? ApiGateway { get; }
    IContainer? RabbitMqContainer { get; }
    DatabaseContext? ProfileDataDb { get; }
    DatabaseContext? BrokerServicesDb { get; }
    IReadOnlyCollection<IContainer> Containers { get; }
    AuthAccessEnvironment AuthAccess { get; }
    IdentityServerEnvironment IdentityServer { get; }
    Task StartAsync(Func<IContainerEnvironmentBuilder, Task> onAfterDatabaseStartup);
    string GetNameSeed(string containerName);
    IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId);
    IEnumerable<IBusinessDomainEnvironment> GetEnvironments();
}