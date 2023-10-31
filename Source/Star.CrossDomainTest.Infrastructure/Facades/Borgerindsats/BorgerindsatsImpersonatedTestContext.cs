namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public class BorgerindsatsImpersonatedTestContext : ImpersonatedTestContextBase<BorgerindsatsFacades>
    {
        public BorgerindsatsImpersonatedTestContext(BorgerindsatsFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
