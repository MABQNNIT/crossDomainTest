using Star.CrossDomainTest.Infrastructure.Facades.Match;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    public class MatchImpersonatedTestContext : ImpersonatedTestContextBase<MatchFacades>
    {
        public MatchImpersonatedTestContext(MatchFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}