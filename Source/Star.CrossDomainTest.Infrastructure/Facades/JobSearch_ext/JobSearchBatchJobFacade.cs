using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchBatchJobFacade : IBatchJobFacade
{
    private readonly ICorrelationIdCollector _correlationIdCollector;

    public JobSearchBatchJobFacade(ICorrelationIdCollector correlationIdCollector)
    {
        _correlationIdCollector = correlationIdCollector;
    }

    public GdprDeleteCvBatchJob GdprDeleteCv => new(_correlationIdCollector);

    public HandleDeceasedPersonsBatchJob HandleDeceasedPersons => new(_correlationIdCollector);
}
