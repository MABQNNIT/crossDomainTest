using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using NUnit.Framework;
using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Common.Helpers.Cpr;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Common.Teleporter.Export;
using Star.CrossDomainTest.Infrastructure.Facades;
using Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Brugeradministration_ext;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext;
using Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Komposit;
using Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Match;
using Star.CrossDomainTest.Infrastructure.Facades.Match_ext;
using Star.CrossDomainTest.Infrastructure.Facades.SqlServer_ext;
using Star.CrossDomainTest.Infrastructure.Facades.StarTools;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext;
using Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats_ext;
using Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext;
using Star.CrossDomainTest.Infrastructure.Facades_ext.Kontaktforloeb;
using Star.CrossDomainTest.Infrastructure.Helpers.Event;
using Star.CrossDomainTest.Infrastructure.Helpers.EventMonitor;
using Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator;
using Star.CrossDomainTest.TestDataBuilder;
using Star.Foundation.CodeLists;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Configuration;
using Star.Foundation.Framework.Extensions;
using Star.Foundation.Framework.Logging.Audit;
using Star.Foundation.WebApiCore.Audit;
using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure;

/// <summary>
/// TestExecutor is responsible for creating a test environment which has all the necessary test data and dependencies
/// Each test should create exactly one new instance of TestExecutor and use it to execute the test.
///
/// Remember to surround TestExecutor with an 'await using' statement to ensure that the environment is disposed after the test has run.
/// Sample usage: See <seealso cref="CrossDomainTest.Tests.Examples.DemoApp"/>
/// </summary>
public class TestExecutor : IAsyncDisposable
{
    /// <summary>
    /// This property gives you access to the environment that the test is running in. Be aware that dependent on how the environment is setup nested properties might be null.
    /// Use this property when you need to call into other APIs what need current environment as argument.
    /// </summary>
    public IContainerEnvironment Environment { get; }

    /// <summary>
    /// This property container the test person/citizen that the test is running on behalf of.
    /// If your test does not need any TestPerson you can use the TestPersonBuilder.NoTestPerson method.
    /// This framework does not support more than one TestPerson. 
    /// </summary>
    public TestPerson TestPerson { get; }

    /// <summary>
    /// This property gives you access to the service provider that is used to resolve dependencies in the test.
    /// </summary>
    public IServiceProvider ServiceProvider { get; }

    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
    public readonly bool ShowRunningBrowser = OperatingSystem.IsWindows();

    public const int DEFAULT_UI_TIMEOUT_SECONDS = 20;

    /// <summary>
    /// Clients should use TestExecutor.Create(...) to create a new instance of TestExecutor.
    /// </summary>
    private TestExecutor(IContainerEnvironment environment, TestPerson testPerson)
    {
        Environment = environment;
        TestPerson = testPerson;
        ServiceProvider = BuildServiceProvider();
    }

    /// <summary>
    /// Change the CPR number of the TestPerson to new CPR number. The generated CPR number will be a test-CPR and will be GDPR-compliant
    /// </summary>
    /// <returns>The new CPR of the TestPerson.</returns>
    public async Task<CivilRegistrationIdentifier> SwitchCpr()
    {
        CivilRegistrationIdentifier cpr = new(TestPerson.CivilRegistrationIdentifier);
        for (int i = 0; i < 3; i++)
        {
            string newCpr = await new RandomCprGenerator().Generate(cpr.GetAge(), _ => Task.FromResult(false));
            if (newCpr != cpr.Value)
            {
                TestPerson.CivilRegistrationIdentifier = newCpr;
                return new CivilRegistrationIdentifier(TestPerson.CivilRegistrationIdentifier);
            }
        }
        throw new Exception("Unable to generate new unique cpr number");
    }

    /// <summary>
    /// After this method has been called you have a ready-to-use environment with all the test data that you have requested by the builder.
    /// </summary>
    public static async Task<TestExecutor> Create(ICrossDomainTestPersonBuilder builder, IContainerEnvironmentBuilder environmentBuilder)
    {
        ISecurityContext securityContext = BuildDefaultSecurityContext();
        DateTime expiryDateTime = GetExpiryDate();

        IContainerEnvironment environment = await StartReusableEnvironment(environmentBuilder);
        return await CreateFromExistingEnvironmentInternal(environment, securityContext, expiryDateTime, builder);
    }

    public static async Task<TestExecutor> CreateForMiljoesikring(ICrossDomainTestPersonBuilder builder)
    {
        return await Create(builder, ContainerEnvironmentBuilderFactory.CreateFull());
    }

    public static Task<TestExecutor> CreateFromExistingEnvironment(ICrossDomainTestPersonBuilder builder, IContainerEnvironment? environment)
    {
        if (environment is null)
        {
            throw new ArgumentNullException(nameof(environment));
        }

        ISecurityContext securityContext = BuildDefaultSecurityContext();
        DateTime expiryDateTime = GetExpiryDate();

        return CreateFromExistingEnvironmentInternal(environment, securityContext, expiryDateTime, builder);
    }

    private static DateTime GetExpiryDate()
    {
        //TODO: Hvad skal vi sætte expiryDateTime til, når vi kører test?
        return DateTime.Now.AddHours(1);
    }

    private static async Task<TestExecutor> CreateFromExistingEnvironmentInternal(IContainerEnvironment environment, ISecurityContext securityContext, DateTime expiryDateTime, ICrossDomainTestPersonBuilder builder)
    {
        await using var sp = BuildServiceProvider();
        TestPerson testPerson = await builder.Build(environment, securityContext, expiryDateTime, sp.GetRequiredService<IAuditLogger>(), CancellationToken.None);

        return new TestExecutor(environment, testPerson);
    }

    private static ISecurityContext BuildDefaultSecurityContext()
    {
        return new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("CrossDomainTest", "CrossDomainTest", null, RequestUserTypeCodeList.System)
            .Build();
    }

    //TODO: move to a separate helper class
    public static string ExtractGuid(string inputString)
    {
        string guidPattern = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
        Guid guid = Regex.Match(inputString, guidPattern).Success
            ? new Guid(Regex.Match(inputString, guidPattern).Value)
            : throw new Exception("GUID not found in the input string.");

        return guid.ToString();
    }

    /// <summary>
    /// This method ensures to populate basic WebServiceUsers to the ProfileData database.
    /// We create users independently of the test actually uses that specific component.
    ///
    /// Update here if new UserGroups are added to the system.
    /// </summary>
    private static async Task OnAfterDatabaseStartup(IContainerEnvironment environment)
    {
        var securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("CrossDomainTest", "CrossDomainTest", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        //TODO: Dette step skal kun køres på tom database
        //await new Star.Borgerkommunikation.CrossDomainTest.BorgerkommunikationStaticTestDataCreatorFactory()
        //    .Create(environment.Borgerkommunikation.Database.GetConnectionString(true))
        //    .Create(securityContext);

        //var starIdentityFactory = new AuthAccessEngine.CrossDomainTest.TestIdentityCreatorFactory().Create(environment.AuthAccessEngine.Database.GetConnectionString());
        //starIdentityFactory
        //    .WithIdentityKey(ExtractGuid(Constants.StarClientCert.SubjectName))
        //    .WithSystem2SystemUser(true)
        //    .AsActiveIdentity()
        //    .WithStarAccess()
        //    .WithLastLogon(DateTime.Today.AddMinutes(-30));
        //await starIdentityFactory.Create(new NullBuilderInput(), securityContext);

        //var jobcenterIdentityFactory = new TestIdentityCreatorFactory().Create(environment.AuthAccessEngine.Database.GetConnectionString());
        //jobcenterIdentityFactory
        //    .WithIdentityKey(ExtractGuid(Constants.JobCenterClientCert.SubjectName))
        //    .WithSystem2SystemUser(true)
        //    .AsActiveIdentity()
        //    .WithLastLogon(DateTime.Today.AddMinutes(-30))
        //    .WithAccessRole(AccessRoleCodeList.Jobcenter, OrganisationTypeCodeList.JobCenter, "10100")
        //    .WithAccessRole(AccessRoleCodeList.Jobcenter, OrganisationTypeCodeList.JobCenter, "75100")
        //    .WithAccessRole(AccessRoleCodeList.Jobcenter, OrganisationTypeCodeList.JobCenter, "53000")
        //    .WithAccessRole(AccessRoleCodeList.Jobcenter, OrganisationTypeCodeList.JobCenter, "15700");
        //await jobcenterIdentityFactory.Create(new NullBuilderInput(), securityContext);

        //var unemploymentFundIdentityFactory = new TestIdentityCreatorFactory().Create(environment.AuthAccessEngine.Database.GetConnectionString());
        //unemploymentFundIdentityFactory
        //    .WithIdentityKey(ExtractGuid(Constants.UnemploymentFundClientCert.SubjectName))
        //    .WithSystem2SystemUser(true)
        //    .AsActiveIdentity()
        //    .WithLastLogon(DateTime.Today.AddMinutes(-30))
        //    .WithAccessRole(AccessRoleCodeList.Akasse, OrganisationTypeCodeList.AKasse, "15")
        //    .WithAccessRole(AccessRoleCodeList.Akasse, OrganisationTypeCodeList.AKasse, "17")
        //    .WithAccessRole(AccessRoleCodeList.Akasse, OrganisationTypeCodeList.AKasse, "42")
        //    .WithAccessScope(AccessScopeCodeList.KompositTilmeldingWrite, OrganisationTypeCodeList.AKasse, "15");
        //await unemploymentFundIdentityFactory.Create(new NullBuilderInput(), securityContext);
    }

    private class NullBuilderInput : IBuilderInput
    {
        public string CivilRegistrationIdentifier => throw new NotSupportedException();
    }

    /// <summary>
    /// Sets up the DI-container for the test.
    /// Add here if you need to add more services to the service provider.
    /// </summary>
    private static ServiceProvider BuildServiceProvider()
    {
        IServiceCollection services = new ServiceCollection();
        AddFeatureManagementDependencies(services);
        services.AddSingleton<ICorrelationIdCollector, CorrelationIdCollector>();
        services.AddSingleton<EventWaiter>();

        if (ConfigurationHelper.GetStarConfigurationRoot().GetValue<bool?>("UseNullEventMonitor") == true)
        {
            services.AddSingleton<IEventMonitor, NullEventMonitor>();
        }
        else
        {
            services.AddSingleton<IEventMonitor, EventMonitor>();
        }
        services.AddTransient<BorgerindsatsBatchJobFacade>();
        services.AddTransient<BorgerkommunikationBatchJobFacade>();
        services.AddTransient<EksterneDataBatchJobFacade>();
        services.AddTransient<EksternKommunikationBatchJobFacade>();
        services.AddTransient<JobSearchBatchJobFacade>();
        services.AddTransient<KontaktforloebBatchJobFacade>();
        services.AddTransient<MatchBatchJobFacade>();
        services.AddTransient<KompositBatchJobFacade>();
        services.AddTransient<TaxonomyBatchJobFacade>();
        services.AddTransient<VirksomhedsIndsatsBatchJobFacade>();
        services.AddTransient<VisiteringOgStatusBatchJobFacade>();
        services.AddTransient<YdelsesudstillingBatchJobFacade>();
        services.AddTransient<NoBatchJobFacade>();
        services.AddTransient<StarToolsBatchJobFacade>();

        services.AddTransient<IBorgerindsatsDefaultDataProvider, BorgerindsatsDefaultDataProvider>();
        services.AddTransient<IBorgerkommunikationDefaultDataProvider, BorgerkommunikationDefaultDataProvider>();
        services.AddTransient<IEksternKommunikationDefaultDataProvider, EksternKommunikationDefaultDataProvider>();
        services.AddTransient<IEksterneDataDefaultDataProvider, EksterneDataDefaultDataProvider>();
        services.AddTransient<IJobSearchDefaultDataProvider, JobSearchDefaultDataProvider>();
        services.AddTransient<IKontaktforloebDefaultDataProvider, KontaktforloebDefaultDataProvider>();
        services.AddTransient<IMatchDefaultDataProvider, MatchDefaultDataProvider>();
        services.AddTransient<IKompositDefaultDataProvider, KompositDefaultDataProvider>();
        services.AddTransient<ITaxonomyDefaultDataProvider, TaxonomyDefaultDataProvider>();
        services.AddTransient<IVirksomhedsIndsatsDefaultDataProvider, VirksomhedsIndsatsDefaultDataProvider>();
        services.AddTransient<IVisiteringOgStatusDefaultDataProvider, VisiteringOgStatusDefaultDataProvider>();
        services.AddTransient<IYdelsesudstillingDefaultDataProvider, YdelsesudstillingDefaultDataProvider>();

        services.AddSingleton<IBorgerindsatsEndpointProvider>(_ => new BorgerindsatsEndpointProvider());
        services.AddSingleton<IBorgerkommunikationEndpointProvider>(_ => new BorgerkommunikationEndpointProvider());
        services.AddSingleton<IEksternKommunikationEndpointProvider>(_ => new EksternKommunikationEndpointProvider());
        services.AddSingleton<IEksterneDataEndpointProvider>(_ => new EksterneDataEndpointProvider());
        services.AddSingleton<IJobSearchEndpointProvider>(_ => new JobSearchEndpointProvider());
        services.AddSingleton<IKontaktforloebEndpointProvider>(_ => new KontaktforloebEndpointProvider());
        services.AddSingleton<IMatchEndpointProvider>(_ => new MatchEndpointProvider());
        services.AddSingleton<IKompositEndpointProvider>(_ => new KompositEndpointProvider());
        services.AddSingleton<ITaxonomyEndpointProvider>(_ => new TaxonomyEndpointProvider());
        services.AddSingleton<IVirksomhedsIndsatsEndpointProvider>(_ => new VirksomhedsIndsatsEndpointProvider());
        services.AddSingleton<IVisiteringOgStatusEndpointProvider>(_ => new VisiteringOgStatusEndpointProvider());
        services.AddSingleton<IYdelsesudstillingEndpointProvider>(_ => new YdelsesudstillingEndpointProvider());
        services.AddHttpClient<WireMockTestContext>().AddPolicyHandler(GetRetryPolicy());
        services.AddTransient<ISecurityContextProvider, SecurityContextProvider>();

        IConfiguration con = ConfigurationHelper.GetStarConfigurationRoot();
        services.AddSingleton(x => con);
        services.AddCertificateLoader(ClientCertificateFactory.StarClientCertificate.CertificateKey, con.GetSection("DFDGCertInfo"));
        services.AddCertificateLoader(ClientCertificateFactory.AKasseClientCertificate.CertificateKey, con.GetSection("DFDGCertInfo")); //TODO: correct path
        services.AddCertificateLoader(ClientCertificateFactory.JobCenterClientCertificate.CertificateKey, con.GetSection("DFDGCertInfo")); //TODO: correct path
        services.AddTestDataBuilder();
        services.AddTeleporterExport();
        services.AddAuditLogger<CrossDomainAuditLogger>();
        return services.BuildServiceProvider();
    }

    private static void AddFeatureManagementDependencies(IServiceCollection services)
    {
        // Because the check to add APM requests an IFeatureManager, we have to register an IConfiguration
        // and the feature flags
        //var configuration = ConfigurationHelper.GetStarConfigurationRoot(
        //    x => x.AddInMemoryCollection([
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableJwtSecurity", "true"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableUnsecureHttpTraffic", "true"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableMedlemskabstilknytningsService", "false"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableJwtTokenValidation", "false"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableKestrel", "true"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableJsonConsoleFormat", "false"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableFileLogging", "true"),
        //        new KeyValuePair<string, string?>("FeatureManagement__EnableElasticApm", "false"),
        //        new KeyValuePair<string, string?>("FeatureManagement__UseSerilogForKyndryl", "false"),
        //    ]));
        //services.AddSingleton<IConfiguration>(configuration);
    }

    private static AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        return retryPolicy;
    }

    private async Task SaveContainerLogs(IContainerEnvironment containerEnvironment)
    {
        StringBuilder sb = new();
        //foreach (var c in containerEnvironment.Containers.OrderBy(x => x.GetType().Name).ThenBy(x => x.Name))
        //{
        //    var (stdout, stdError) = await c.GetLogsAsync(timestampsEnabled: true).ConfigureAwait(false);
        //    string sha = await DockerUtil.GetImageShaAsync(c.Name);
        //    sb.AppendLine($"============================{c.Name}============================");
        //    sb.AppendLine($"Container: {c.Name}, Image: {c.Image.FullName} {sha}");
        //    sb.AppendLine("----------------------------stdout----------------------------");
        //    sb.AppendLine(stdout);
        //    sb.AppendLine("----------------------------stderr----------------------------");
        //    sb.AppendLine(stdError);
        //}

        //string path = Path.Combine(System.Environment.CurrentDirectory, $"log_{containerEnvironment.GetEnvironmentCode()}.txt");
        //await Console.Out.WriteLineAsync("Saving logs to file: " + path);
        string fullLog = sb.ToString();
        await Console.Out.WriteLineAsync(fullLog);
        //await File.WriteAllTextAsync(path, fullLog);
    }

    /// <summary>
    /// Gives access to the JobSearch domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public JobSearchTestContext InJobSearch()
    {
        var args = TestContextArgs<JobSearchBatchJobFacade>.Create<JobSearchBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new JobSearchTestContext(args);
    }

    /// <summary>
    /// Gives access to the EksternKommunikation domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public EksternKommunikationTestContext InEksternKommunikation()
    {
        var args = TestContextArgs<BorgerkommunikationBatchJobFacade>.Create<EksternKommunikationBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new EksternKommunikationTestContext(args);
    }

    /// <summary>
    /// Gives access to the Borgerkommunikation domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public BorgerkommunikationTestContext InBorgerkommunikation()
    {
        var args = TestContextArgs<BorgerkommunikationBatchJobFacade>.Create<BorgerkommunikationBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new BorgerkommunikationTestContext(args);
    }

    /// <summary>
    /// Gives access to the VisiteringOgStatus domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public VisiteringOgStatusTestContext InVisiteringOgStatus()
    {
        var args = TestContextArgs<VisiteringOgStatusBatchJobFacade>.Create<VisiteringOgStatusBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new VisiteringOgStatusTestContext(args);
    }

    /// <summary>
    /// Gives access to the KontaktForloeb domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public KontaktforloebTestContext InKontaktforloeb()
    {
        var args = TestContextArgs<KontaktforloebBatchJobFacade>.Create<KontaktforloebBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new KontaktforloebTestContext(args);
    }

    /// <summary>
    /// Gives access to the BorgerIndsats domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public BorgerinsdatsTestContext InBorgerindsats()
    {
        var args = TestContextArgs<BorgerindsatsBatchJobFacade>.Create<BorgerindsatsBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new BorgerinsdatsTestContext(args);
    }

    /// <summary>
    /// Gives access to the VirksomhedsIndsats domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public VirksomhedsIndsatsTestContext InVirksomhedsIndsats()
    {
        var args = TestContextArgs<VirksomhedsIndsatsBatchJobFacade>.Create<VirksomhedsIndsatsBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new VirksomhedsIndsatsTestContext(args);
    }

    /// <summary>
    /// Gives access to the Match domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public MatchTestContext InMatch()
    {
        var args = TestContextArgs<MatchBatchJobFacade>.Create<MatchBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new MatchTestContext(args);
    }

    /// <summary>
    /// Gives access to the Komposit domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public KompositTestContext InKomposit()
    {
        var args = TestContextArgs<KompositBatchJobFacade>.Create<KompositBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new KompositTestContext(args);
    }

    /// <summary>
    /// Gives access to the Ydelsesudstilling domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public YdelsesudstillingTestContext InYdelsesudstilling()
    {
        var args = TestContextArgs<YdelsesudstillingBatchJobFacade>.Create<YdelsesudstillingBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new YdelsesudstillingTestContext(args);
    }

    /// <summary>
    /// Gives access to the Taxonomy domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public TaxonomyTestContext InTaxonomy()
    {
        var args = TestContextArgs<TaxonomyBatchJobFacade>.Create<TaxonomyBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new TaxonomyTestContext(args);
    }

    /// <summary>
    /// Gives access to the EKsterneData domain in a strongly typed manner. Use for making api call to the domain.
    /// </summary>
    public EksterneDataTestContext InEksterneData()
    {
        var args = TestContextArgs<EksterneDataBatchJobFacade>.Create<EksterneDataBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new EksterneDataTestContext(args);
    }

    public StarToolsTestContext InStarTools()
    {
        var args = TestContextArgs<StarToolsBatchJobFacade>.Create<StarToolsBatchJobFacade>(TestPerson, ServiceProvider, Environment);
        return new StarToolsTestContext(args);
    }

    /// <summary>
    /// Gives access to the Custom mock server (wiremock) for an external dependency.
    /// </summary>
    public WireMockTestContext InCustomMockServer(ILocalEndpoint endpoint)
    {
        return new WireMockTestContext(ServiceProvider.GetRequiredService<IHttpClientFactory>(), endpoint);
    }

    /// <summary>
    /// Gives access to JobAG for making UI tests in a strongly typed manner.
    /// Requires that the JobAG web app is accessible from the environment.
    /// </summary>
    public async Task<JobAGTestContext> CreateJobAGContext(string? browser = null, string? device = null)
    {
        IBrowserContext browserContext = await GetBrowserContext(addSfUiCert: true, browser, device);
        IPage page = await browserContext.NewPageAsync();
        string url = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("jobagUi");

        return new JobAGTestContext(CreateArguments(page, url, browser, device));
    }

    /// <summary>
    /// Gives access to VITAS for making UI tests in a strongly typed manner.
    /// Requires that the VITAS web app is accessible from the environment.
    /// </summary>
    public async Task<VitasTestContext> CreateVitasContext(string? browser = null, string? device = null)
    {
        IBrowserContext browserContext = await GetBrowserContext(addSfUiCert: false, browser, device);
        IPage page = await browserContext.NewPageAsync();
        string url = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("vitasWeb");

        return new VitasTestContext(CreateArguments(page, url, browser, device));
    }

    /// <summary>
    /// Gives access to Brugeradministration for making UI tests in a strongly typed manner.
    /// Requires that the Brugeradministration web app is accessible from the environment.
    /// </summary>
    public async Task<BrugeradministrationTestContext> CreateBrugeradministrationContext(string? browser = null, string? device = null)
    {
        var browserContext = await GetBrowserContext(addSfUiCert: true, browser, device);
        var page = await browserContext.NewPageAsync();

        return new BrugeradministrationTestContext(CreateArguments(page, CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("brugeradministration"), browser, device));
    }

    /// <summary>
    /// Gives access to LSS for making UI tests in a strongly typed manner.
    /// Requires that the LSS web app is added to the environment.
    /// </summary>
    public async Task<LssTestContext> CreateLssContext(string? browser = null, string? device = null)
    {
        // Use 10 minute timeout for LSS due to slow deployment environments

        var browserContext = await GetBrowserContext(addSfUiCert: true, browser, device);

        var page = await browserContext.NewPageAsync();

        return new LssTestContext(CreateArguments(page, CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("lss"), browser, device));
    }

    public async Task<MitIdSimulatorTestContext> CreateMitIdSimulatorContext(string? browser = null, string? device = null)
    {
        var browserContext = await GetBrowserContext(addSfUiCert: false, browser, device);

        var page = await browserContext.NewPageAsync();

        return new MitIdSimulatorTestContext(CreateArguments(page, "https://mitidsimulator.test-devtest4-nemlog-in.dk", browser, device));
    }

    /// <summary>
    /// Gives access to Taxonomy Admin for making UI tests in a strongly typed manner.
    /// Requires that the Taxonomy Admin web app is added to the environment.
    /// </summary>
    // Update the existing CreateTaxonomyAdminContext method in TestExecutor.cs
    // to ensure it uses the same certificate authentication as LSS
    public async Task<TaxonomyAdminTestContext> CreateTaxonomyAdminContext(string? browser = null, string? device = null)
    {
        // Use the same certificate setup as LSS (addSfUiCert: true)
        var browserContext = await GetBrowserContext(addSfUiCert: true, browser, device, timeoutSeconds: 180);
        var page = await browserContext.NewPageAsync();

        // URL will be determined by the Network configuration, similar to LSS
        string url = CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("taxonomyAdminUi");

        return new TaxonomyAdminTestContext(CreateArguments(page, url, browser, device));
    }

    /// <summary>
    /// Gives access to Jobnet for making UI tests in a strongly typed manner.
    /// Requires that the Jobnet web app is added to the environment.
    /// </summary>
    public async Task<JobnetTestContext> CreateExternalJobnetContext(string? browser = null, string? device = null)
    {
        IBrowserContext browserContext = await GetBrowserContext(addSfUiCert: true, browser, device, timeoutSeconds: 30);
        IPage page = await browserContext.NewPageAsync();
        return new JobnetTestContext(CreateArguments(page, CrossDomainConfigurationExtensions.GetExternalEnvironmentUrl("jobnetUi"), browser, device));
    }

    /// <summary>
    /// Gives access to the event broker for sending explicit events.
    /// Primary use case is to simulate events that comes from DFDG Classic.
    /// </summary>
    public EventBrokerTestContext InEventBroker()
    {
        return new EventBrokerTestContext(TestContextArgs<NoBatchJobFacade>.Create<NoBatchJobFacade>(TestPerson, ServiceProvider, Environment));
    }

    /// <summary>
    /// Gives access to the SqlServer explicit investigating of the current state in the database.
    /// </summary>
    public SqlServerTestContext InSqlServer()
    {
        throw new NotImplementedException("Not implemented yet");
        //return new SqlServerTestContext(Environment.DatabaseServer.Container);
    }

    /// <summary>
    /// Disposes the test context and all resources that has been created.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        await SaveContainerLogs(Environment);

        //lets ensure that Guid.Empty has not been used - eg. as MetaDataJson correlation id
        //TODO: Fix extented events
        //var faultedItems = await Environment.DatabaseServer.Container.GetExtendedEventWrapper().GetExtendedEvents(x => x.SqlText is not null && x.SqlText.Contains(Guid.Empty.ToString()));

        //TODO: include below assert when we have fixed issues with Guid.Empty
        //Assert.AreEqual(0, faultedItems.Count, "Guid.Empty has been used in sql which seems suspicious");

        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }
        _playwright?.Dispose();

        //TODO: Fix extented events
        //await Environment.DatabaseServer.Container.GetExtendedEventWrapper().StopExtendedEvents();
        GC.SuppressFinalize(this);
    }

    private UiTestArguments CreateArguments(IPage page, string baseUri, string? browser, string? device)
    {

        if (_playwright is null)
        {
            throw new InvalidOperationException(nameof(_playwright) + " cannot be null");
        }
        if (_browser is null)
        {
            throw new InvalidOperationException(nameof(_browser) + " cannot be null");
        }

        return new UiTestArguments(this, _playwright, _browser, page, new Uri(baseUri), device);
    }

    /// <summary>
    /// If you need to support more that the chromium browser, then you need to extend this method
    /// </summary>
    private async Task<IBrowserContext> GetBrowserContext(
    bool addSfUiCert,
    string? browser = null,
    string? deviceName = null,
    int timeoutSeconds = DEFAULT_UI_TIMEOUT_SECONDS)
    {
        TestContext testContext = TestContext.CurrentContext;

        string prefix = ServiceProvider.GetRequiredService<IConfiguration>()
            .GetValue<string>("TestResultsPath") ?? "/app/playwright/";

        string videoFolder = Path.Combine(prefix, "videos");
        if (!Directory.Exists(videoFolder))
            Directory.CreateDirectory(videoFolder);

        string outputFolder = Path.Combine(
        videoFolder,
        testContext.Test.ClassName ?? "UnknownClass",
        string.Concat((testContext.Test.Name ?? "UnknownTest").Where(c => !Path.GetInvalidFileNameChars().Contains(c)))
);

        _playwright ??= await Playwright.CreateAsync();

        // 🔹 Use browser from TestCaseData
        IBrowserType browserType = browser switch
        {
            null => _playwright.Chromium,
            Browsers.Chrome => _playwright.Chromium,
            Browsers.Firefox => _playwright.Firefox,
            Browsers.Safari => _playwright.Webkit,
            Browsers.Edge => _playwright.Chromium,
            _ => throw new ArgumentException($"Unknown browser: {browser}")
        };

        BrowserTypeLaunchOptions launchOptions = new()
        {
            Headless = !ShowRunningBrowser
        };

        if (browser == Browsers.Edge)
            launchOptions.Channel = "msedge";

        _browser ??= await browserType.LaunchAsync(launchOptions);

        // Default context options
        var contextOptions = new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true,
            RecordVideoDir = outputFolder,
            HttpCredentials = null,
            ClientCertificates = addSfUiCert
                ? new[]
                {
                "lss", "amportal", "taxonomyAdminUi", "starLoginCertificateOidc", "starloginUi"
                }.Select(Extensions.GetStarUiCertificate).ToArray()
                : null
        };

        // Apply device if specified
        if (!string.IsNullOrWhiteSpace(deviceName) &&
            _playwright.Devices.TryGetValue(deviceName, out var deviceDescriptor))
        {
            contextOptions = new BrowserNewContextOptions(deviceDescriptor)
            {
                IgnoreHTTPSErrors = contextOptions.IgnoreHTTPSErrors,
                RecordVideoDir = contextOptions.RecordVideoDir,
                HttpCredentials = contextOptions.HttpCredentials,
                ClientCertificates = contextOptions.ClientCertificates
            };
        }

        _context ??= await _browser.NewContextAsync(contextOptions);
        _context.SetDefaultTimeout((float)TimeSpan.FromSeconds(timeoutSeconds).TotalMilliseconds);

        return _context;
    }


    public static async Task<IContainerEnvironment> StartReusableEnvironment(IContainerEnvironmentBuilder environmentBuilder)
    {
        return await environmentBuilder.StartEnvironment(OnAfterDatabaseStartup);
    }

    public class CrossDomainAuditLogger : AuditLoggerBase<CrossDomainAuditLogger>
    {
        public CrossDomainAuditLogger(ILogger<CrossDomainAuditLogger> logger) : base(logger)
        {
        }

        protected override string GetUser()
        {
            return "CrossDomainTest-app";
        }
    }
}