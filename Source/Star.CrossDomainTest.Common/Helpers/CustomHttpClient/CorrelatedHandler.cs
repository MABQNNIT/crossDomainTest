using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal class CorrelatedHandler : DelegatingHandler, ICustomHandler
{
    public CorrelatedHandler(CustomHandler inner) : base(inner)
    {
    }
    
    public Guid? CorrelationId { get; private set; }
        
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        CorrelationId = Guid.NewGuid();
        request.Headers.Add("X-CorrelationId", CorrelationId.ToString());
        return await base.SendAsync(request, cancellationToken);
    }
}
