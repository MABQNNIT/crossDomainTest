using Microsoft.Extensions.DependencyInjection;
using Star.Foundation.Framework.Security;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public abstract class ServiceFacadeBase<TService>
    {
        protected ServiceFacadeBase(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            TestPerson = testPerson;
            SecurityContext = securityContext;
            ServiceProvider = serviceProvider;
        }

        public ITestPerson TestPerson { get; }
        public ISecurityContext SecurityContext { get; }
        public IServiceProvider ServiceProvider { get; }

        protected abstract string GetEndpoint();

        protected abstract TService GetServiceClient(HttpClient httpClient);

        protected async Task<TResponse> Execute<TResponse>(Func<TService, Task<TResponse>> expression)
        {
            using (IServiceScope scope = ServiceProvider.CreateScope())
            {
                ICorrelationIdCollector collector = scope.ServiceProvider.GetRequiredService<ICorrelationIdCollector>();

                CustomHttpClient httpClient = HttpClientFactory.Create(GetEndpoint());
                TService service = GetServiceClient(httpClient);
                TResponse response = await expression(service);

                Guid? correlationId = httpClient.GetCorrelationId();
                if (correlationId.HasValue)
                {
                    collector.AddCorrelationId(correlationId.Value);
                }

                return response;
            }
        }

        protected async Task Execute(Func<TService, Task> expression)
        {
            Func<TService, Task<object>> func = async s =>
            {
                await expression(s);
                return new object();
            };

            await Execute(func);
        }
    }
}
