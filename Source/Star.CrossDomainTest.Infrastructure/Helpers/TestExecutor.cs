using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats;
using Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch;
using Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb;
using Star.CrossDomainTest.Infrastructure.Facades.Match;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats;
using Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling;
using BorgerkommunikationBatchJobFacade = Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation.BorgerkommunikationBatchJobFacade;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class TestExecutor : IAsyncDisposable
{
    private readonly IContainerEnvironmentBuilder _containerEnvironmentBuilder;
    public TestPerson TestPerson { get; private set; }
    public IServiceProvider ServiceProvider { get; }

    private TestExecutor(IContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
        ServiceProvider = BuildServiceProvider();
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

    public static async Task<TestExecutor> Create(TestPersonBuilder builder, IContainerEnvironmentBuilder environmentBuilder)
    {
        TestExecutor executor = new TestExecutor(environmentBuilder);
        await environmentBuilder.StartAsync();
        executor.TestPerson = await builder.Build(environmentBuilder);

        static string ExtractGuid(string inputString)
        {
            string guidPattern = @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";
            Guid guid = Regex.Match(inputString, guidPattern).Success
                ? new Guid(Regex.Match(inputString, guidPattern).Value)
                : throw new Exception("GUID not found in the input string."); 

            return guid.ToString();
        }

        if (environmentBuilder.ProfileDataDbContainer is not null)
        {
            var b = new ProfileDataBuilder(environmentBuilder.ProfileDataDbContainer.GetConnectionString(true));
            await b.Build(ExtractGuid(Constants.ModerniseringFunktionscertifikatCertInfo.SubjectName));
        }

        return executor;
    }

    private IServiceProvider BuildServiceProvider()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<ICorrelationIdCollector, CorrelationIdCollector>();
        services.AddSingleton<EventHandlerManager>();
        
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

        services.AddTransient<IBorgerindsatsDefaultDataProvider, BorgerindsatsDefaultDataProvider>();
        services.AddTransient<IBorgerkommunikationDefaultDataProvider, BorgerkommunikationDefaultDataProvider>();
        services.AddTransient<IEksternKommunikationDefaultDataProvider, EksternKommunikationDefaultDataProvider>();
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
        services.AddSingleton<IJobSearchEndpointProvider>(x => new JobSearchEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IKontaktforloebEndpointProvider>(x => new KontaktforloebEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IMatchEndpointProvider>(x => new MatchEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<ITaxonomyEndpointProvider>(x => new TaxonomyEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IVirksomhedsIndsatsEndpointProvider>(x => new VirksomhedsIndsatsEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IVisiteringOgStatusEndpointProvider>(x => new VisiteringOgStatusEndpointProvider(_containerEnvironmentBuilder));
        services.AddSingleton<IYdelsesudstillingEndpointProvider>(x => new YdelsesudstillingEndpointProvider(_containerEnvironmentBuilder));

        services.AddHttpClient<WireMockTestContext>().AddPolicyHandler(GetRetryPolicy());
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
            sb.AppendLine($"----------------------------stdout----------------------------");
            sb.AppendLine(stdout);
            sb.AppendLine($"----------------------------stderr----------------------------");
            sb.AppendLine(stdError);
        }

        string path = Path.Combine(Environment.CurrentDirectory, containerEnvironment.GetNameSeed("log") + ".txt");
        await Console.Out.WriteLineAsync("Saving logs to file: " + path);
        await File.WriteAllTextAsync(path, sb.ToString());
    }

    public JobSearchTestContext InJobSearch()
    {
        return new JobSearchTestContext(TestPerson, ServiceProvider.GetRequiredService<JobSearchBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public EksternKommunikationTestContext InEksternKommunikation()
    {
        return new EksternKommunikationTestContext(TestPerson, ServiceProvider.GetRequiredService<EksternKommunikationBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public BorgerkommunikationTestContext InBorgerkommunikation()
    {
        return new BorgerkommunikationTestContext(TestPerson, ServiceProvider.GetRequiredService<BorgerkommunikationBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public VisiteringOgStatusTestContext InVisiteringOgStatus()
    {
        return new VisiteringOgStatusTestContext(TestPerson, ServiceProvider.GetRequiredService<VisiteringOgStatusBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public KontaktforloebTestContext InKontaktforloeb()
    {
        return new KontaktforloebTestContext(TestPerson, ServiceProvider.GetRequiredService<KontaktforloebBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public BorgerinsdatsTestContext InBorgerindsats()
    {
        return new BorgerinsdatsTestContext(TestPerson, ServiceProvider.GetRequiredService<BorgerindsatsBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public VirksomhedsIndsatsTestContext InVirksomhedsIndsats()
    {
        return new VirksomhedsIndsatsTestContext(TestPerson, ServiceProvider.GetRequiredService<VirksomhedsIndsatsBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public MatchTestContext InMatch()
    {
        return new MatchTestContext(TestPerson, ServiceProvider.GetRequiredService<MatchBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public YdelsesudstillingTestContext InYdelsesudstilling()
    {
        return new YdelsesudstillingTestContext(TestPerson, ServiceProvider.GetRequiredService<YdelsesudstillingBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public TaxonomyTestContext InTaxonomy()
    {
        return new TaxonomyTestContext(TestPerson, ServiceProvider.GetRequiredService<TaxonomyBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public EksterneDataTestContext InEksterneData()
    {
        return new EksterneDataTestContext(TestPerson, ServiceProvider.GetRequiredService<EksterneDataBatchJobFacade>(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public WireMockTestContext InCustomMockServer(ILocalEndpoint endpoint)
    {
        return new WireMockTestContext(ServiceProvider.GetRequiredService<IHttpClientFactory>(), endpoint);
    }

    public async ValueTask DisposeAsync()
    {
        await SaveContainerLogs(_containerEnvironmentBuilder);

        if (_containerEnvironmentBuilder is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }
}