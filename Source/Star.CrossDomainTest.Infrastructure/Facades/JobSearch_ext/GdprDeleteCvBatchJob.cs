using Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class GdprDeleteCvBatchJob : BatchJobBase
{
    public GdprDeleteCvBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-GDPR-SletCv";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}