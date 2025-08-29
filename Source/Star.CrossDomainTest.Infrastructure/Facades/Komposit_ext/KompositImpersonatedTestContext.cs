using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Facades.Komposit;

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