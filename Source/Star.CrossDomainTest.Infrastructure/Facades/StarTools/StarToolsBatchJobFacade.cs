using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.StarTools;

public class StarToolsBatchJobFacade : IBatchJobFacade
{
    private readonly ICorrelationIdCollector _correlationIdCollector;

    public StarToolsBatchJobFacade(ICorrelationIdCollector correlationIdCollector)
    {
        _correlationIdCollector = correlationIdCollector;
    }

    public DeleteSyntheticPersonsBatchJob DeleteSyntheticPersons => new(_correlationIdCollector);
}