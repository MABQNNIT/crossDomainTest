namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface ICorrelationIdCollector
{
    void AddCorrelationId(Guid correlationId);
    IEnumerable<Guid> GetCollectedCorrelationIds();
    Guid GetLatestCorrelationId();
}