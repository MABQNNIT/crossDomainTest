using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal class CustomHttpClient : HttpClient
{
    private readonly CustomHandler _handler;

    public CustomHttpClient(CustomHandler handler) : base(handler)
    {
        _handler = handler;
    }

    public Guid? GetCorrelationId()
    {
        return _handler.CorrelationId;
    }
}