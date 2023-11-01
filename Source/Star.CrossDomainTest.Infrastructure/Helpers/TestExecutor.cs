using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using NUnit.Framework;
using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using Star.CrossDomainTest.Infrastructure.Facades;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;
using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker.Publisher;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet;
using Star.CrossDomainTest.Infrastructure.Facades.Lss;
using Star.CrossDomainTest.Infrastructure.Facades.Match;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock;
using Star.Foundation.EventBroker.Publish.Extensions;
using Star.Foundation.EventBroker.Shared.Notification;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Cqs.Decorators.EventBrokerPublisher;
using Star.Foundation.Framework.DependencyInjection;
using Star.Foundation.Framework.Logging;
using Star.Foundation.Framework.Utilities.Correlation;
using System.Net.Http;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin;
using Star.CrossDomainTest.Infrastructure.Facades.SqlServer;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class TestExecutor : IAsyncDisposable
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;
    public TestPerson TestPerson { get; }
    public IServiceProvider ServiceProvider { get; }
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    private TestExecutor(IContainerEnvironmentBuilder containerEnvironmentBuilder, TestPerson testPerson)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
        TestPerson = testPerson;
        ServiceProvider = BuildServiceProvider(_containerEnvironmentBuilder);
    }

    public string SwitchCpr()
    {
        CivilRegistrationIdentifier cpr = new(TestPerson.CivilRegistrationIdentifier);
        for (int i = 0; i < 3; i++)
        {
            string newCpr = new RandomCprGenerator().Generate(cpr.GetAge(), _ => false);
            if (newCpr != cpr.Value)
            {
                TestPerson.CivilRegistrationIdentifier = newCpr;
                return TestPerson.CivilRegistrationIdentifier;
            }
        }
        throw new Exception("Unable to generate new cpr number");
    }

    /// <summary>
    /// After this method has been called you have an ready-to-use environment with all the test data that you have requested by the builder.
    /// </summary>
    public static async Task<TestExecutor> Create(TestPersonBuilder builder, IContainerEnvironmentBuilder environmentBuilder)
    {
        await environmentBuilder.StartAsync(OnAfterDatabaseStartup);
        var testPerson = await builder.Build(environmentBuilder);

        TestExecutor executor = new TestExecutor(environmentBuilder, testPerson);
        return executor;
    }

    private static string ExtractGuid(string inputString)
    {
        string guidPattern = @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
        Guid guid = Regex.Match(inputString, guidPattern).Success
            ? new Guid(Regex.Match(inputString, guidPattern).Value)
            : throw new Exception("GUID not found in the input string.");

        return guid.ToString();
    }

    private static async Task OnAfterDatabaseStartup(IContainerEnvironmentBuilder builder)
    {
        if (builder.ProfileDataDb is not null)
        {
            string functionCertificateUserName = ExtractGuid(Constants.ModerniseringFunktionscertifikatCertInfo.SubjectName);
            string lssUserName = Constants.LSSClientCertInfo.SubjectName;

            await new ProfileDataBuilder(builder.ProfileDataDb.GetConnectionString(true))
                .AddWebServiceUser(functionCertificateUserName, x => x
                    .WithStarApplication(StarApplication.DFDG, StarApplication.Jobnet)
                    .WithOrganisation(OrganisationTypeCodeList.JobCenter, "10100", "75100", "53000")
                    .WithOrganisation(OrganisationTypeCodeList.AKasse, "15", "17", "42"))
                .AddWebServiceUser(lssUserName, x => x.WithStarApplication(StarApplication.LSS))
                .Build();
        }
    }

    private IServiceProvider BuildServiceProvider(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<ICorrelationIdCollector, CorrelationIdCollector>();
        services.AddSingleton<EventWaiter>();
        services.AddSingleton<IEventMonitor, EventMonitor>();
        services.AddTransient<BorgerindsatsBatchJobFacade>();
        services.AddTransient<BorgerkommunikationBatchJobFacade>();
        services.AddTransient<EksterneDataBatchJobFacade>();
        services.AddTransient<EksternKommunikationBatchJobFacade>();
        services.AddTransient<JobSearchBatchJobFacade>();
        services.AddTransient<KontaktforloebBatchJobFacade>();
        services.AddTransient<MatchBatchJobFacade>();
        services.AddTransient<TaxonomyBatchJobFacade>();
        services.AddTransient<VirksomhedsIndsatsBatchJobFacade>();
        services.AddTransient<VisiteringOgStatusBatchJobFacade>();
        services.AddTransient<YdelsesudstillingBatchJobFacade>();
        services.AddTransient<NoBatchJobFacade>();

        services.AddTransient<IBorgerindsatsDefaultDataProvider, BorgerindsatsDefaultDataProvider>();
        services.AddTransient<IBorgerkommunikationDefaultDataProvider, BorgerkommunikationDefaultDataProvider>();
        services.AddTransient<IEksternKommunikationDefaultDataProvider, EksternKommunikationDefaultDataProvider>();
        services.AddTransient<IEksterneDataDefaultDataProvider, EksterneDataDefaultDataProvider>();
        services.AddTransient<IJobSearchDefaultDataProvider, JobSearchDefaultDataProvider>();
        services.AddTransient<IKontaktforloebDefaultDataProvider, KontaktforloebDefaultDataProvider>();
        services.AddTransient<IMatchDefaultDataProvider, MatchDefaultDataProvider>();
        services.AddTransient<ITaxonomyDefaultDataProvider, TaxonomyDefaultDataProvider>();
        services.AddTransient<IVirksomhedsIndsatsDefaultDataProvider, VirksomhedsIndsatsDefaultDataProvider>();
        services.AddTransient<IVisiteringOgStatusDefaultDataProvider, VisiteringOgStatusDefaultDataProvider>();
        services.AddTransient<IYdelsesudstillingDefaultDataProvider, YdelsesudstillingDefaultDataProvider>();

        services.AddSingleton<IBorgerindsatsEndpointProvider>(x => new BorgerindsatsEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IBorgerkommunikationEndpointProvider>(x => new BorgerkommunikationEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IEksternKommunikationEndpointProvider>(x => new EksternKommunikationEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IEksterneDataEndpointProvider>(x => new EksterneDataEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IJobSearchEndpointProvider>(x => new JobSearchEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IKontaktforloebEndpointProvider>(x => new KontaktforloebEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IMatchEndpointProvider>(x => new MatchEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<ITaxonomyEndpointProvider>(x => new TaxonomyEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IVirksomhedsIndsatsEndpointProvider>(x => new VirksomhedsIndsatsEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IVisiteringOgStatusEndpointProvider>(x => new VisiteringOgStatusEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IYdelsesudstillingEndpointProvider>(x => new YdelsesudstillingEndpointProvider(_containerEnvironmentBuilder));

        services.AddHttpClient<WireMockTestContext>().AddPolicyHandler(GetRetryPolicy());
        services.AddTransient<ISecurityContextProvider, SecurityContextProvider>();
        if (containerEnvironmentBuilder.RabbitMqContainer is not null)
        {
            //add event publishing dependencies
            var config = Container.Extensions.GetRabbitMqConfiguration($"localhost", containerEnvironmentBuilder.RabbitMqContainer.GetMappedPublicPort(5672));
            services.AddScoped<IIdentificationProvider, IdentificationProvider>();
            services.AddScoped<ICertificateSerialNumberResolver, CertificateSerialNumberResolver>();
            services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
            services.AddScoped<IEventMessageLogger, StarStructuredEventMessageLogger>();
            services.AddFeatures(options =>
            {
                options.AddPipelineExtension(new EventBrokerPublisherPipelineExtension());
            }, new[] { GetType().Assembly });
            services.AddEventPublisher(eventPublisherOptions =>
                {
                    eventPublisherOptions.LogOutgoingEventMessages = true;
                },
                options => options.Application = StarApplication.Uspecificeret, config);

            services.AddScoped<INotificationWriter, NotificationWriterAndReader>();
            services.AddTransient(x => (INotificationReader)x.GetRequiredService<INotificationWriter>());
        }
        return services.BuildServiceProvider();
    }

    private static AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        return retryPolicy;
    }

    private static async Task SaveContainerLogs(IContainerEnvironmentBuilder containerEnvironment)
    {
        StringBuilder sb = new();

        foreach (var c in containerEnvironment.Containers
                     .OrderBy(x => x.Name)
                     .Where(x => x is not MsSqlContainer)) //we do not save logs from sql server as they are usually not interesting in troubleshooting
        {
            var (stdout, stdError) = await c.GetLogsAsync(timestampsEnabled: true).ConfigureAwait(false);

            sb.AppendLine($"============================{c.Name}============================");
            sb.AppendLine($"{c.Image.FullName}");
            sb.AppendLine("----------------------------stdout----------------------------");
            sb.AppendLine(stdout);
            sb.AppendLine("----------------------------stderr----------------------------");
            sb.AppendLine(stdError);
        }

        string path = Path.Combine(Environment.CurrentDirectory, containerEnvironment.GetNameSeed("log") + ".txt");
        await Console.Out.WriteLineAsync("Saving logs to file: " + path);
        await File.WriteAllTextAsync(path, sb.ToString());
    }

    public JobSearchTestContext InJobSearch()
    {
        var args = TestContextArgs<JobSearchBatchJobFacade>.Create<JobSearchBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new JobSearchTestContext(args);
    }

    public EksternKommunikationTestContext InEksternKommunikation()
    {
        var args = TestContextArgs<BorgerkommunikationBatchJobFacade>.Create<EksternKommunikationBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new EksternKommunikationTestContext(args);
    }

    public BorgerkommunikationTestContext InBorgerkommunikation()
    {
        var args = TestContextArgs<BorgerkommunikationBatchJobFacade>.Create<BorgerkommunikationBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new BorgerkommunikationTestContext(args);
    }

    public VisiteringOgStatusTestContext InVisiteringOgStatus()
    {
        var args = TestContextArgs<VisiteringOgStatusBatchJobFacade>.Create<VisiteringOgStatusBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new VisiteringOgStatusTestContext(args);
    }

    public KontaktforloebTestContext InKontaktforloeb()
    {
        var args = TestContextArgs<KontaktforloebBatchJobFacade>.Create<KontaktforloebBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new KontaktforloebTestContext(args);
    }

    public BorgerinsdatsTestContext InBorgerindsats()
    {
        var args = TestContextArgs<BorgerindsatsBatchJobFacade>.Create<BorgerindsatsBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new BorgerinsdatsTestContext(args);
    }

    public VirksomhedsIndsatsTestContext InVirksomhedsIndsats()
    {
        var args = TestContextArgs<VirksomhedsIndsatsBatchJobFacade>.Create<VirksomhedsIndsatsBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new VirksomhedsIndsatsTestContext(args);
    }

    public MatchTestContext InMatch()
    {
        var args = TestContextArgs<MatchBatchJobFacade>.Create<MatchBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new MatchTestContext(args);
    }

    public YdelsesudstillingTestContext InYdelsesudstilling()
    {
        var args = TestContextArgs<YdelsesudstillingBatchJobFacade>.Create<YdelsesudstillingBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new YdelsesudstillingTestContext(args);
    }

    public TaxonomyTestContext InTaxonomy()
    {
        var args = TestContextArgs<TaxonomyBatchJobFacade>.Create<TaxonomyBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new TaxonomyTestContext(args);
    }

    public EksterneDataTestContext InEksterneData()
    {
        var args = TestContextArgs<EksterneDataBatchJobFacade>.Create<EksterneDataBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder);
        return new EksterneDataTestContext(args);
    }

    public WireMockTestContext InCustomMockServer(ILocalEndpoint endpoint)
    {
        return new WireMockTestContext(ServiceProvider.GetRequiredService<IHttpClientFactory>(), endpoint);
    }

    public async Task<LssTestContext> CreateLssContext()
    {
        if (_containerEnvironmentBuilder.Lss is null)
        {
            throw new InvalidOperationException($"{nameof(_containerEnvironmentBuilder.Lss)} is not added to {nameof(ContainerEnvironmentBuilder)}");
        }

        var browserContext = await GetBrowserContext();
        var page = await browserContext.NewPageAsync();
        return new (new (this, page, new Uri(_containerEnvironmentBuilder.Lss.ToDockerExternalHttpsEndpoint())));
    }

    public async Task<TaxonomyAdminTestContext> CreateTaxonomyAdminContext()
    {
        if (_containerEnvironmentBuilder.TaxonomyAdmin?.WebApp is null)
        {
            throw new InvalidOperationException($"{nameof(_containerEnvironmentBuilder.TaxonomyAdmin)} is not added to {nameof(ContainerEnvironmentBuilder)}");
        }

        var browserContext = await GetBrowserContext();
        var page = await browserContext.NewPageAsync();
        return new (new (this, page, new Uri(_containerEnvironmentBuilder.TaxonomyAdmin!.WebApp!.ToDockerExternalHttpsEndpoint())));
    }

    public async Task<JobnetTestContext> CreateJobnetContext()
    {
        //if (_containerEnvironmentBuilder.JobnetApp.WebApp is null)
        //{
        //    throw new InvalidOperationException($"Jobnet is not added to {nameof(ContainerEnvironmentBuilder)}");
        //}

        IBrowserContext browserContext = await GetBrowserContext();
        IPage page = await browserContext.NewPageAsync();
        //return new JobnetTestContext(new UiTestArguments(this, page, new Uri(_containerEnvironmentBuilder.JobnetApp.WebApp.ToDockerExternalHttpsEndpoint())));
        return new JobnetTestContext(new UiTestArguments(this, page, new Uri("https://jobnet-ui.star.localhost/")));
    }

    public EventBrokerTestContext InEventBroker()
    {
        return new EventBrokerTestContext(TestContextArgs<NoBatchJobFacade>.Create<NoBatchJobFacade>(TestPerson, ServiceProvider, _containerEnvironmentBuilder));
    }
    public SqlServerTestContext InSqlServer()
    {
        return new SqlServerTestContext(_containerEnvironmentBuilder.GetSqlServer());
    }

    public async ValueTask DisposeAsync()
    {
        await SaveContainerLogs(_containerEnvironmentBuilder);
        await _containerEnvironmentBuilder.GetSqlServer().GetExtentedEventWrapper().StopExtentedEvents();
        //lets ensure that Guid.Empty has not been used - eg. as MetaDataJson correlation id

        //TODO: below code can be introduced when all silos used star.foundation >= 2023.4.0.73 (as this version introduces 
        //var faultedItems = await _containerEnvironmentBuilder.GetSqlServer().GetExtentedEventWrapper().GetExtendedEvents(x=> x.SqlText is not null && x.SqlText.Contains(Guid.Empty.ToString()));
        //Assert.AreEqual(0, faultedItems.Count, "Guid.Empty has been used in sql which seems suspicious");

        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }
        _playwright?.Dispose();

        if (_containerEnvironmentBuilder is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }

    private async Task<IBrowserContext> GetBrowserContext()
    {
        //consider to handle more browser types: _playwright.Chromium (IBrowserType)

        TestContext testContext = TestContext.CurrentContext;
        string outputFolder = $"videos/{testContext.Test.ClassName}/{testContext.Test.Name}/";

        _playwright ??= await Playwright.CreateAsync();
        _browser ??= await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions() { Headless = true });
        _context ??= await _browser.NewContextAsync(new BrowserNewContextOptions()
        {
            RecordVideoDir = outputFolder,
        });

        return _context;
    }
}

