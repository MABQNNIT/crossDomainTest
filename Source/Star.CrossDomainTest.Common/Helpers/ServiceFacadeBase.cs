using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using System.Net.Http;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public abstract class ServiceFacadeBase<TService>
{
    protected ServiceFacadeBase(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        TestPerson = testPerson;
        SecurityContext = securityContext;
        ServiceProvider = serviceProvider;
    }

    public TestPerson TestPerson { get; }
    public ISecurityContext SecurityContext { get; }
    public IServiceProvider ServiceProvider { get; }

    protected abstract string GetEndpoint();

    protected abstract TService GetServiceClient(HttpClient httpClient);

    protected async Task<TResponse> Execute<TResponse>(Func<TService, Task<TResponse>> expression, string? idempotentHeader = null)
    {
        using IServiceScope scope = ServiceProvider.CreateScope();
        ICorrelationIdCollector collector = scope.ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        IClientCertificate clientCert = ClientCertificateFactory.Create(SecurityContext.Actor.Authority.OrganisationType, ServiceProvider);

        CustomHttpClient.CustomHttpClient httpClient = HttpClientFactory.Create(GetEndpoint(), clientCert);

        if (!string.IsNullOrEmpty(idempotentHeader))
        {
            httpClient.DefaultRequestHeaders.Add("x-requestId", idempotentHeader);
        }

        TService service = GetServiceClient(httpClient);
        TResponse response;
        try
        {
            response = await expression(service);
        }
        finally
        {
            Guid? correlationId = httpClient.GetCorrelationId();
            if (correlationId.HasValue)
            {
                collector.AddCorrelationId(correlationId.Value);
            }
        }

        return response;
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