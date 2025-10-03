using Star.CrossDomainTest.Common.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

namespace Star.CrossDomainTest.Common.Helpers.Container;

public interface IContainerEnvironment
{
    IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; }
    DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; set; }
    DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; set; }
    DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; set; }
    DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; set; }
    DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; set; }
    DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; set; }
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
    AuthAccessEngineEnvironment AuthAccessEngine { get; }
    MedlemskabstilknytningEnvironment Medlemskabstilknytning { get; }
    IdentityServerEnvironment IdentityServer { get; }
    //StarLoginCertificateOidcEnvironment StarLoginCertificateOidc { get; }
    StarLoginUiEnvironment StarLoginUi { get; }
    StarToolsEnvironment StarTools { get; }
    IActiveEnvironments ActiveEnvironments { get; set; }
    //DatabaseServer DatabaseServer { get; }
    IEnumerable<IBusinessDomainEnvironment> GetBusinessDomains();
}