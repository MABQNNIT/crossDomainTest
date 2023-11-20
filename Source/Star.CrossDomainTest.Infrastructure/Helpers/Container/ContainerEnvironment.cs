using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironment : IContainerEnvironment
{
    //Github and azure devops have slightly different patterns for version naming. Will be equalized over time when github repos move to AzureDevops.
    internal const string ImageVersionGithub = "latest-stable-2024-1";
    private const string ImageVersionAzureDevops = "latest-stable-2023.4";
    private const string ImageVersionJobnet = "latest-stable-2024.2"; //Jobnet runs for now it's own branch pattern
    private const string ImageVersionTaxonomy = "latest-stable"; //taxonomy will soon be moved to AzureDevops and is for now not aligned with other namings.

    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; internal set; }
    public IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; } = new List<DockerMockedServer<WebHookMockServerEndpoint>>();
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; internal set; }
    public DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; internal set; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; internal set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; internal set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; internal set; }

    public JobSearchEnvironment JobSearch { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null, null, null);
    public EksterneDataEnvironment EksterneData { get; internal set; } = new(ImageVersionGithub, null, null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null, null, null, null);
    public BorgerkommunikationEnvironment Borgerkommunikation { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null);
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null);
    public KontaktforloebEnvironment Kontaktforloeb { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null);
    public BorgerindsatsEnvironment Borgerindsats { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null, null);
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null, null);
    public MatchEnvironment Match { get; internal set; } = new(ImageVersionGithub, null, null);
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; internal set; } = new(ImageVersionGithub, null, null, null, null, null, null);
    public LssEnvironment Lss { get; internal set; } = new(ImageVersionGithub, null);
    public JobnetEnvironment JobnetApp { get; internal set; } = new(ImageVersionJobnet, null, null, null);
    public TaxonomyEnvironment Taxonomy { get; internal set; } = new(ImageVersionTaxonomy, null, null);
    public TaxonomyAdminEnvironment TaxonomyAdmin { get; internal set; } = new(ImageVersionAzureDevops, null, null);
    public IdentityServerEnvironment IdentityServer { get; internal set; } = new(ImageVersionAzureDevops, null, null);
    public DatabaseServer DatabaseServer { get; internal set; }
    public AuthAccessEnvironment AuthAccess { get; internal set; } = new(ImageVersionAzureDevops, null, null);
    public ApiGatewayEnvironment ApiGateway { get; internal set; } = new(ImageVersionAzureDevops, null);
    public EventBrokerEnvironment EventBroker { get; internal set; } = new(ImageVersionGithub, null);

    public JobSearchEnvironment JobSearch { get; internal set; } = new("latest-stable", null, null, null, null, null, null);
    public EksterneDataEnvironment EksterneData { get; internal set; } = new("latest-stable", null, null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; internal set; } = new("latest-stable", null, null, null, null, null, null, null, null);
    public BorgerkommunikationEnvironment Borgerkommunikation { get; internal set; } = new("latest-stable", null, null, null, null, null);
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; internal set; } = new("latest-stable", null, null, null, null, null);
    public KontaktforloebEnvironment Kontaktforloeb { get; internal set; } = new("latest-stable", null, null, null, null, null);
    public BorgerindsatsEnvironment Borgerindsats { get; internal set; } = new("latest-stable", null, null, null, null, null, null);
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; internal set; } = new("latest-stable", null, null, null, null, null, null);
    public MatchEnvironment Match { get; internal set; } = new("latest-stable", null, null);
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; internal set; } = new("latest-stable", null, null, null, null, null, null);
    public WebAppContainer? Lss { get; internal set; }
    public JobnetEnvironment JobnetApp { get; internal set; } = new("latest-stable-2024.2", null, null, null);
    public TaxonomyEnvironment Taxonomy { get; internal set; } = new("latest-stable", null, null);
    public TaxonomyAdminEnvironment TaxonomyAdmin { get; internal set; } = new("latest-stable-2023.4", null, null);
    public IdentityServerEnvironment IdentityServer { get; internal set; } = new("latest-stable-2023.4", null, null);
    public StarLoginCertificateOidcEnvironment StarLoginCertificateOidc { get; internal set; } = new("latest-stable-2023.4", null, null);
    public StarLoginUiEnvironment StarLoginUi { get; internal set; } = new("latest-stable-2023.4", null, null);
    public DatabaseServer DatabaseServer { get; internal set; }
    public AuthAccessEnvironment AuthAccess { get; internal set; } = new("latest-stable-2023.4", null, null);
    public WebApiContainer? ApiGateway { get; internal set; }
    public IContainer? RabbitMqContainer { get; internal set; }

    public DatabaseContext? ProfileDataDb { get; internal set; }
    public DatabaseContext? BrokerServicesDb { get; internal set; }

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
    }

    public IReadOnlyCollection<IContainer> Containers { get; internal set; } = new List<IContainer>(0);

    private readonly string _environmentCode = GenerateRandomSeed();
    public static string GenerateRandomSeed() => Guid.NewGuid().ToString("D").Substring(0, 4);
    public string GetEnvironmentCode() => _environmentCode;
}