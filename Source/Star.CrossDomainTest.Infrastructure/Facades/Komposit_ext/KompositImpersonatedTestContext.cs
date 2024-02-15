using Star.CrossDomainTest.Infrastructure.Facades.Komposit;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    public class KompositImpersonatedTestContext : ImpersonatedTestContextBase<KompositFacades>
    {
        public KompositImpersonatedTestContext(KompositFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}