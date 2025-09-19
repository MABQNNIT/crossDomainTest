using Star.CrossDomainTest.Common.Helpers.BatchJob;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class HandleDeceasedPersonsBatchJob : BatchJobBase
{
    public HandleDeceasedPersonsBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-HandleDeceasedPersons";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}