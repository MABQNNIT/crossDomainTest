using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal class CustomHttpClient : HttpClient
{
    private readonly ICustomHandler? _handler;

    public CustomHttpClient(DelegatingHandler handler) : base(handler)
    {
        if (handler is ICustomHandler)
        {
            _handler = handler as ICustomHandler;
        }
    }

    public Guid? GetCorrelationId()
    {
        return _handler?.CorrelationId;
    }
}