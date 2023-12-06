using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    public class MatchImpersonatedTestContext : ImpersonatedTestContextBase<MatchFacades>
    {
        public MatchImpersonatedTestContext(MatchFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}