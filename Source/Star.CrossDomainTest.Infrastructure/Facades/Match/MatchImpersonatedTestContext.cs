namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    public class MatchImpersonatedTestContext : ImpersonatedTestContextBase<MatchFacades>
    {
        public MatchImpersonatedTestContext(MatchFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x=> x.Match, eventMonitor, correlationIdCollector)
        {
        }
    }
}