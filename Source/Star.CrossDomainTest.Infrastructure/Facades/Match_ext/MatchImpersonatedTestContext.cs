using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Facades.Match;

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