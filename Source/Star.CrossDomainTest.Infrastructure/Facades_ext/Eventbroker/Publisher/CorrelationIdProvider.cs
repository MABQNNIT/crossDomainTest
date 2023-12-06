using Star.Foundation.Framework.Utilities.Correlation;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker.Publisher;

public class CorrelationIdProvider : ICorrelationIdProvider
{
    private readonly Guid _correlationId = Guid.NewGuid();

    public Guid GetCorrelationId() => _correlationId;
}
