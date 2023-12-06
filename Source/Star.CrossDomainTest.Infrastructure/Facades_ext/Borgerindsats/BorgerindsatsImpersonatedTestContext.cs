using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public class BorgerindsatsImpersonatedTestContext : ImpersonatedTestContextBase<BorgerindsatsFacades>
    {
        public BorgerindsatsImpersonatedTestContext(BorgerindsatsFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
