namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

public class BorgerstamdataOpdateretEventV2BatchJob : BatchJobBase
{
    public BorgerstamdataOpdateretEventV2BatchJob(ICorrelationIdCollector correlationIdCollector) : base(correlationIdCollector)
    {
    }

    public override string Name => "BorgerstamdataOpdateretEventV2";

    protected override IContainer GetContainer(IContainerEnvironmentBuilder environment, Guid correlationId)
    {
        return environment.WithEksterneDataEventPublisher(this, correlationId);
    }
}