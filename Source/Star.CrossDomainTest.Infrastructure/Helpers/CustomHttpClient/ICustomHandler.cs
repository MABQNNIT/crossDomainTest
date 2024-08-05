using System.Net.Http;

namespace Star.CrossDomainTest.Infrastructure.Helpers.CustomHttpClient;

internal interface ICustomHandler
{
    public Guid? CorrelationId { get; }
}
