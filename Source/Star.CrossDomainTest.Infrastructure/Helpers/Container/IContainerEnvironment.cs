using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironment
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
    KompositEnvironment Komposit { get; }
    YdelsesudstillingEnvironment Ydelsesudstilling { get; }
    LssEnvironment Lss { get; }
    JobnetEnvironment? JobnetApp { get; }
    ApiGatewayEnvironment ApiGateway { get; }
    EventBrokerEnvironment EventBroker { get; }
    DatabaseContext? ProfileDataDb { get; }
    DatabaseContext? BrokerServicesDb { get; }
    AuthAccessEngineEnvironment AuthAccessEngine { get; }
    MedlemskabstilknytningEnvironment Medlemskabstilknytning { get; }
    IdentityServerEnvironment IdentityServer { get; }
    //StarLoginCertificateOidcEnvironment StarLoginCertificateOidc { get; }
    StarLoginUiEnvironment StarLoginUi { get; }
    DatabaseServer DatabaseServer { get; }
    IEnumerable<IBusinessDomainEnvironment> GetBusinessDomains();
    IReadOnlyCollection<IContainer>? Containers { get; }
    /// <summary>
    /// Gets the unique container name prefix which identifies all containers that are a part of this environment.
    /// In this way we can have several environments running at the same time.
    /// </summary>
    string GetEnvironmentCode();
}