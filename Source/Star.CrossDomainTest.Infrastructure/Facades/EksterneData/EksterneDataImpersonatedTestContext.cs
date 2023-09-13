namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

public class EksterneDataImpersonatedTestContext : ImpersonatedTestContextBase<EksterneDataFacades>
{
    public EksterneDataImpersonatedTestContext(EksterneDataFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, x=> x.EksterneData, eventMonitor, correlationIdCollector)
    {
    }
}