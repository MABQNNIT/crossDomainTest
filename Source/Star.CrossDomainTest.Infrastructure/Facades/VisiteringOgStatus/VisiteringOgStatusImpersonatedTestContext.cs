namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    public class VisiteringOgStatusImpersonatedTestContext : ImpersonatedTestContextBase<VisiteringOgStatusFacades>
    {
        public VisiteringOgStatusImpersonatedTestContext(VisiteringOgStatusFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x => x.VisiteringOgStatus, eventMonitor, correlationIdCollector)
        {
        }
    }
}
