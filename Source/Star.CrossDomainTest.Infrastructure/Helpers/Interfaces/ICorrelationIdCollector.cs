namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

public interface ICorrelationIdCollector
{
    void AddCorrelationId(Guid correlationId);
    IEnumerable<Guid> GetCollectedCorrelationIds();
    Guid GetLatestCorrelationId();
}