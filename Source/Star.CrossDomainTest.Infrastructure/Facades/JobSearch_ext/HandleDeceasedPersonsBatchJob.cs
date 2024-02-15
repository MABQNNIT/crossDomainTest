using Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class HandleDeceasedPersonsBatchJob : BatchJobBase
{
    public HandleDeceasedPersonsBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-HandleDeceasedPersons";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}