using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

internal class CorrelationIdCollector : ICorrelationIdCollector
{
    private readonly HashSet<Guid> _correlationIds = new();
    private Guid? _latestCorrelationId = null;

    public void AddCorrelationId(Guid correlationId)
    {
        if (!_correlationIds.Contains(correlationId))
        {
            _correlationIds.Add(correlationId);
            _latestCorrelationId = correlationId;
        }
    }

    public Guid GetLatestCorrelationId()
    {
        return _latestCorrelationId ?? throw new Exception("CorrelationId not set yet");
    }

    public IEnumerable<Guid> GetCollectedCorrelationIds() => _correlationIds;
}