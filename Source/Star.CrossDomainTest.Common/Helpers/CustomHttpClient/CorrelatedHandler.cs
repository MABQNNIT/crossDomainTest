using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.Helpers.CustomHttpClient;

internal class CorrelatedHandler : DelegatingHandler, ICustomHandler
{
    public CorrelatedHandler(CustomHandler inner) : base(inner)
    {
    }
    
    public Guid? CorrelationId { get; private set; }
        
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        CorrelationId = Guid.NewGuid();
        request.Headers.Add(CommonHttpHeaders.CorrelationIdHeader, CorrelationId.ToString());
        return await base.SendAsync(request, cancellationToken);
    }
}
