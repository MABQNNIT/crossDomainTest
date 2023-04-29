using Microsoft.Extensions.DependencyInjection;
using Polly.Extensions.Http;
using Star.CrossDomainTest.Infrastructure.EventHandling;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Facades.WireMock;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.CrossDomainTestFramework;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Polly;
using Polly.Retry;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class TestExecutor : IDisposable
    {
        public ITestPerson TestPerson { get; private set; }
        public IServiceProvider ServiceProvider { get; }
        private ContainerEnvironment? _containerEnvironment;

        private readonly EventReceiverExecutedInterceptor _eventReceiverExecutedInterceptor;

        private TestExecutor()
        {
            ServiceProvider = BuildServiceProvider();
            ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();

            _eventReceiverExecutedInterceptor = new EventReceiverExecutedInterceptor(correlationIdCollector, this);

            EventHandlerExecutedListener.EventHandlerExecuted += _eventReceiverExecutedInterceptor.HandleEventHandlerExecuted;
        }

        public static async Task<TestExecutor> Create(TestPersonBuilder builder, ContainerEnvironmentBuilder environmentBuilder)
        {
            TestExecutor executor = new TestExecutor();
            executor._containerEnvironment = environmentBuilder.Build();
            await executor._containerEnvironment.StartAll();
            executor.TestPerson = await builder.Build(environmentBuilder);

            if (environmentBuilder.HasItem(x => x.Container.Name.Contains(ContainerEnvironmentBuilder.ProfileDataDb)))
            {
                new ProfileDataBuilder(Constants.GetProfileDataConnectionString(true)).Build(Constants.ModerniseringFunktionscertifikatFid);
            }
            return executor;
        }

        private IServiceProvider BuildServiceProvider()
        {
            IServiceCollection services = new ServiceCollection();
            services.AddSingleton<EventReceiverExecutedInterceptor>();
            services.AddCrossSiteTestFramework();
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

        public void Dispose()
        {
            ServiceProvider.GetRequiredService<EventHandlerManager>().WaitForAllEventHandlers(TimeSpan.FromMinutes(1).TotalMilliseconds).GetAwaiter().GetResult();
            EventHandlerExecutedListener.EventHandlerExecuted -= _eventReceiverExecutedInterceptor.HandleEventHandlerExecuted;
            _containerEnvironment?.Dispose();
        }

        public JobSearchTestContext InJobSearch()
        {
            return new JobSearchTestContext(TestPerson, new JobSearchBatchJobFacade(), ServiceProvider);
        }

        public TaxonomyTestContext InTaxonomy()
        {
            return new TaxonomyTestContext(TestPerson, new TaxonomyBatchJobFacade(), ServiceProvider);
        }

        public EksterneDataTestContext InEksterneData()
        {
            ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
            return new EksterneDataTestContext(TestPerson, new EksterneDataBatchJobFacade(correlationIdCollector), ServiceProvider);
        }

        public WireMockTestContext InCustomMockServer(CustomMockServerEndpoint endpoint)
        {
            return new WireMockTestContext(ServiceProvider.GetRequiredService<IHttpClientFactory>(), endpoint);
        }
    }
}