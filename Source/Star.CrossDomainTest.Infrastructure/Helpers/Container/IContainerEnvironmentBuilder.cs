using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; }
    DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; }
    DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; }
    DockerMockedServer<JobnetMockServerEndpoint>? Jobnet { get; }
    DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; }
    DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; }
    DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; }
    JobSearchEnvironment JobSearch { get; }
    TaxonomyEnvironment Taxonomy { get; }
    EksterneDataEnvironment EksterneData { get; }
    EksternKommunikationEnvironment EksternKommunikation { get; }
    BorgerkommunikationEnvironment Borgerkommunikation { get; }
    VisiteringOgStatusEnvironment VisiteringOgStatus { get; }
    KontaktforloebEnvironment Kontaktforloeb { get; }
    BorgerindsatsEnvironment Borgerindsats { get; }
    VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; }
    MatchEnvironment Match { get; }
    YdelsesudstillingEnvironment Ydelsesudstilling { get; }
    WebApiContainer? Lss { get; }
    WebApiContainer? ApiGateway { get; }
    IContainer? RabbitMqContainer { get; }
    DatabaseContext? ProfileDataDb { get; }
    DatabaseContext? BrokerServicesDb { get; }
    IReadOnlyCollection<IContainer> Containers { get; }
    Task StartAsync();
    string GetNameSeed(string containerName);
    IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId);
}