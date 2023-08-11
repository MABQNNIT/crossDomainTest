using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    public IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; }
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; }
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; }
    DockerMockedServer<JobnetMockServerEndpoint>? Jobnet { get; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; }
    public JobSearchEnvironment JobSearch { get; }
    public TaxonomyEnvironment Taxonomy { get; }
    public EksterneDataEnvironment EksterneData { get; }
    public EksternKommunikationEnvironment EksternKommunikation { get; }
    public BorgerkommunikationEnvironment Borgerkommunikation { get; }
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; }
    public KontaktforloebEnvironment Kontaktforloeb { get; }
    public BorgerindsatsEnvironment Borgerindsats { get; }
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; }
    public MatchEnvironment Match { get; }
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; }
    public WebApiContainer? Lss { get; }
    public WebApiContainer? ApiGateway { get; }
    public IContainer? RabbitMqContainer { get; }
    public DatabaseContext? ProfileDataDb { get; }
    public DatabaseContext? BrokerServicesDb { get; }
    IReadOnlyCollection<IContainer> Containers { get; }
    Task StartAsync();
    string GetNameSeed(string containerName);
    IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId);
}