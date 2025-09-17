using Star.CrossDomainTest.Common.Helpers.BatchJob;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class GdprDeleteCvBatchJob : BatchJobBase
{
    public GdprDeleteCvBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "JobSearch-GDPR-SletCv";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.JobSearch?.BatchJobRunner;
}