using Star.CrossDomainTest.Common.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.Helpers.Container;

internal class ContainerEnvironment : IContainerEnvironment
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; set; }
    public IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; } = new List<DockerMockedServer<WebHookMockServerEndpoint>>();
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; set; }
    public DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; set; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; set; }

    public JobSearchEnvironment JobSearch { get; internal set; } = new(new(StarApplication.JobSearch), null);
    public EksterneDataEnvironment EksterneData { get; internal set; } = new(new(StarApplication.EksterneData), new("BiStaging"), null);
    public EksternKommunikationEnvironment EksternKommunikation { get; internal set; } = new(new(StarApplication.EksternKommunikation));
    public BorgerkommunikationEnvironment Borgerkommunikation { get; internal set; } = new(new(StarApplication.Borgerkommunikation));
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; internal set; } = new(new(StarApplication.VisiteringOgStatus));
    public KontaktforloebEnvironment Kontaktforloeb { get; internal set; } = new(new(StarApplication.Kontaktforloeb));
    public BorgerindsatsEnvironment Borgerindsats { get; internal set; } = new(new(StarApplication.Borgerindsats));
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; internal set; } = new(new(StarApplication.Virksomhedsindsats));
    public MatchEnvironment Match { get; internal set; } = new(new(StarApplication.Match));
    public KompositEnvironment Komposit { get; internal set; } = new(new(StarApplication.Komposit));
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; internal set; } = new(new(StarApplication.Ydelsesudstilling));
    public LssEnvironment Lss { get; internal set; } = new();
    public JobnetEnvironment JobnetApp { get; internal set; } = new(null);
    public TaxonomyEnvironment Taxonomy { get; internal set; } = new(new(StarApplication.Taxonomy));
    public TaxonomyAdminEnvironment TaxonomyAdmin { get; internal set; } = new();
    public IdentityServerEnvironment IdentityServer { get; internal set; } = new(new("IdentityServer"));
    public StarLoginUiEnvironment StarLoginUi { get; internal set; } = new();
    public IActiveEnvironments ActiveEnvironments { get; set; } = new ActiveEnvironments();
    //public DatabaseServer DatabaseServer { get; internal set; }
    public AuthAccessEngineEnvironment AuthAccessEngine { get; internal set; } = new(new("AuthAccessEngineDb"));
    public MedlemskabstilknytningEnvironment Medlemskabstilknytning { get; internal set; } = new(new("Medlemskabstilknytning"));
    public ApiGatewayEnvironment ApiGateway { get; internal set; } = new();
    public StarToolsEnvironment StarTools { get; internal set; } = new(new(StarApplication.StarTools));

    public IEnumerable<IBusinessDomainEnvironment> GetBusinessDomains()
    {
        yield return Borgerindsats;
        yield return Borgerkommunikation;
        yield return EksterneData;
        yield return EksternKommunikation;
        yield return JobSearch;
        yield return Kontaktforloeb;
        yield return Taxonomy;
        yield return VirksomhedsIndsats;
        yield return VisiteringOgStatus;
        yield return Ydelsesudstilling;
        yield return Match;
        yield return Komposit;
        yield return Medlemskabstilknytning;
    }

    private readonly string _environmentCode = GenerateRandomSeed();
    public static string GenerateRandomSeed() => Guid.NewGuid().ToString("D")[..4];
    public string GetEnvironmentCode() => _environmentCode;
}