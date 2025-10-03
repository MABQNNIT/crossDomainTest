using Star.CrossDomainTest.Common.Helpers.BatchJob;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.StarTools;

public class DeleteSyntheticPersonsBatchJob : BatchJobBase
{
    public DeleteSyntheticPersonsBatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "DeleteSyntheticPersons";

    protected override BuildBatchJobContainerDelegate? GetBatchJobContainer(IContainerEnvironment environment) => environment.EksterneData?.EventPublisherBatchJob;
}