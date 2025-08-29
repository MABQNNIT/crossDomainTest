using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext
{
    public class VisiteringOgStatusImpersonatedTestContext : ImpersonatedTestContextBase<VisiteringOgStatusFacades>
    {
        public VisiteringOgStatusImpersonatedTestContext(VisiteringOgStatusFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
