using Star.CrossDomainTest.Infrastructure.Helpers.BatchJob;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext;

public class BorgerstamdataOpdateretEventV2BatchJob : BatchJobBase
{
    public BorgerstamdataOpdateretEventV2BatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "BorgerstamdataOpdateretEventV2";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.EksterneData?.EventPublisherBatchJob;
}