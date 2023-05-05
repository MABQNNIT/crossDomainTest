using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class TestExecutor : IAsyncDisposable
{
    private readonly ContainerEnvironmentBuilder _containerEnvironmentBuilder;
    public ITestPerson TestPerson { get; private set; }
    public IServiceProvider ServiceProvider { get; }
    private ContainerEnvironment? _containerEnvironment;

    private TestExecutor(ContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        _containerEnvironmentBuilder = containerEnvironmentBuilder;
        ServiceProvider = BuildServiceProvider();
    }

    public static async Task<TestExecutor> Create(TestPersonBuilder builder, ContainerEnvironmentBuilder environmentBuilder)
    {
        TestExecutor executor = new TestExecutor(environmentBuilder);
        executor._containerEnvironment = environmentBuilder.Build();
        await executor._containerEnvironment.StartAll();
        executor.TestPerson = await builder.Build(environmentBuilder);

        if (environmentBuilder.ProfileData is not null)
        {
            var b = new ProfileDataBuilder(Constants.GetConnectionString(true, environmentBuilder.ProfileData));
            await b.Build(Constants.ModerniseringFunktionscertifikatFid);
        }
        return executor;
    }

    private IServiceProvider BuildServiceProvider()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<ICorrelationIdCollector, CorrelationIdCollector>();
        services.AddSingleton<EventHandlerManager>();
        services.AddTransient<IJobSearchDefaultDataProvider, JobSearchDefaultDataProvider>();
        services.AddTransient<IJobSearchEndpointProvider, JobSearchEndpointProvider>();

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

    private static async Task SaveContainerLogs(string uniqueId, ContainerEnvironment containerEnvironment)
    {
        await Console.Out.WriteLineAsync("Gathering logs from containers...");
        StringBuilder sb = new();

        foreach (var c in containerEnvironment.Containers
                     .OrderBy(x => x.Container.Name)
                     .Where(x => !x.Container.Name.Contains("-db.star.localhost"))) //we do not save logs from sql server as they are usually not interesting in troubleshooting
        {
            var (stdout, stdError) = await c.Container.GetLogsAsync(timestampsEnabled: true).ConfigureAwait(false);

            sb.AppendLine($"============================{c.Container.Name}============================");
            sb.AppendLine($"----------------------------stdout----------------------------");
            sb.AppendLine(stdout);
            sb.AppendLine($"----------------------------stderr----------------------------");
            sb.AppendLine(stdError);
        }

        string path = Path.Combine(Environment.CurrentDirectory, uniqueId + ".txt");
        await Console.Out.WriteLineAsync("Saving logs to file: " + path);
        await File.WriteAllTextAsync(path, sb.ToString());
    }

    public JobSearchTestContext InJobSearch()
    {
        return new JobSearchTestContext(TestPerson, new JobSearchBatchJobFacade(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public TaxonomyTestContext InTaxonomy()
    {
        return new TaxonomyTestContext(TestPerson, new TaxonomyBatchJobFacade(), ServiceProvider, _containerEnvironmentBuilder);
    }

    public EksterneDataTestContext InEksterneData()
    {
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new EksterneDataTestContext(TestPerson, new EksterneDataBatchJobFacade(correlationIdCollector), ServiceProvider, _containerEnvironmentBuilder);
    }
    //public async Task WaitForRabbitMqToGetEvent(double timeoutInMilliseconds)
    //{
    //    var RabbitMqContainer = _containerEnvironment?._containers
    //        .SingleOrDefault(x => x.Container.Name == "/myrabbitMq.star.localhost")
    //        ?.Container;

    //    var (stdout, _) = await RabbitMqContainer.GetLogsAsync(timestampsEnabled: false)
    //        .ConfigureAwait(false);
    //    DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);
    //    while (!stdout.Contains("closing AMQP connection"))
    //    {
    //        if (Exception != null)
    //        {
    //            throw Exception;
    //        }

    //        if (DateTime.Now > expiryTime)
    //        {
    //            string message = $"RabbitMq did not pickup an event within the specificed timeout of: {timeoutInMilliseconds} milliseconds";
    //            throw new TimeoutException(message);
    //        }

    //        await Task.Delay(100);
    //        (stdout, _) = await RabbitMqContainer.GetLogsAsync(timestampsEnabled: false)
    //            .ConfigureAwait(false);
    //    }
    //}

    public async Task WaitForJobSearchEventReceiverConsumeEvent(double timeoutInMilliseconds)
    {
        IContainer jobSearchEventReceiverContainer = _containerEnvironment!.Containers
            .Single(x => x.Container.Name == $"/{_containerEnvironmentBuilder.JobSearch!.EventReceiver!.Name}")
            .Container;

        DateTime expiryTime = DateTime.Now.AddMilliseconds(timeoutInMilliseconds);
        string stdout;

        do
        {
            if (DateTime.Now > expiryTime)
            {
                string message = $"JobSearch Eventreceiver did not receive an event within the specificed timeout of: {timeoutInMilliseconds} milliseconds";
                throw new TimeoutException(message);
            }
            await Task.Delay(100);
            (stdout, _) = await jobSearchEventReceiverContainer.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);
        }
        while (!stdout.Contains("Finish consuming"));
    }

    public WireMockTestContext InCustomMockServer(ILocalEndpoint endpoint)
    {
        return new WireMockTestContext(ServiceProvider.GetRequiredService<IHttpClientFactory>(), endpoint);
    }

    public async ValueTask DisposeAsync()
    {
        if (_containerEnvironment is not null)
        {
            await SaveContainerLogs(_containerEnvironmentBuilder.GetUniqueName("logs"), _containerEnvironment);
            _containerEnvironment?.Dispose();
        }
    }
}