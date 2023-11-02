namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

public class BorgerstamdataOpdateretEventV2BatchJob : BatchJobBase
{
    public BorgerstamdataOpdateretEventV2BatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "BorgerstamdataOpdateretEventV2";

    protected override IContainer BuildContainer(IContainerEnvironment builder, Guid correlationId)
    {
        return builder.EksterneData?.EventPublisherBatchJob?.Invoke(Name, correlationId) ?? throw new ArgumentException("Container not configured");
    }
}