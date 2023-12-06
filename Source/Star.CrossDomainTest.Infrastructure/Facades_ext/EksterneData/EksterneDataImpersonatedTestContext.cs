using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

public class EksterneDataImpersonatedTestContext : ImpersonatedTestContextBase<EksterneDataFacades>
{
    public EksterneDataImpersonatedTestContext(EksterneDataFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}