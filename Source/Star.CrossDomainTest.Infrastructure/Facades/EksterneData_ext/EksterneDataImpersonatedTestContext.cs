using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext;

public class EksterneDataImpersonatedTestContext : ImpersonatedTestContextBase<EksterneDataFacades>
{
    public EksterneDataImpersonatedTestContext(EksterneDataFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}