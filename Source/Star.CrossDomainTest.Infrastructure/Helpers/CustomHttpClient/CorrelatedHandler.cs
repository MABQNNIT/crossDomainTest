using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal class CorrelatedHandler : DelegatingHandler, ICustomHandler
{
    public CorrelatedHandler(CustomHandler inner) : base(inner)
    {
    }

    public Guid? CorrelationId =>
        InnerHandler is not null
        ? ((CustomHandler)InnerHandler).CorrelationId
        : null;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-CorrelationId", Guid.NewGuid().ToString());
        return await base.SendAsync(request, cancellationToken);
    }
}
