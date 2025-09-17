using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats_ext
{
    public class VirksomhedsIndsatsImpersonatedTestContext : ImpersonatedTestContextBase<VirksomhedsIndsatsFacades>
    {
        public VirksomhedsIndsatsImpersonatedTestContext(VirksomhedsIndsatsFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
