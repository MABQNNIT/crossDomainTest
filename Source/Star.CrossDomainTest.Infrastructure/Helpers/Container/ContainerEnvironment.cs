using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironment : IContainerEnvironment
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; internal set; }
    public IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; } = new List<DockerMockedServer<WebHookMockServerEndpoint>>();
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; internal set; }
    public DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; internal set; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; internal set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; internal set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; internal set; }

    public JobSearchEnvironment JobSearch { get; internal set; } = new(null, null);
    public EksterneDataEnvironment EksterneData { get; internal set; } = new(null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; internal set; } = new(null);
    public BorgerkommunikationEnvironment Borgerkommunikation { get; internal set; } = new(null);
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; internal set; } = new(null);
    public KontaktforloebEnvironment Kontaktforloeb { get; internal set; } = new(null);
    public BorgerindsatsEnvironment Borgerindsats { get; internal set; } = new(null);
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; internal set; } = new(null);
    public MatchEnvironment Match { get; internal set; } = new(null);
    public KompositEnvironment Komposit { get; internal set; } = new(null);
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; internal set; } = new(null);
    public LssEnvironment Lss { get; internal set; } = new();
    public JobnetEnvironment JobnetApp { get; internal set; } = new(null);
    public TaxonomyEnvironment Taxonomy { get; internal set; } = new(null);
    public TaxonomyAdminEnvironment TaxonomyAdmin { get; internal set; } = new();
    public IdentityServerEnvironment IdentityServer { get; internal set; } = new(null);
    public StarLoginUiEnvironment StarLoginUi { get; internal set; } = new();
    //public DatabaseServer DatabaseServer { get; internal set; }
    public AuthAccessEngineEnvironment AuthAccessEngine { get; internal set; } = new(null);
    public MedlemskabstilknytningEnvironment Medlemskabstilknytning { get; internal set; } = new(null);
    public ApiGatewayEnvironment ApiGateway { get; internal set; } = new();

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