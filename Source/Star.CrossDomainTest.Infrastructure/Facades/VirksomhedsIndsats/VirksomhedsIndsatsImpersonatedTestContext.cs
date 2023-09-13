namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    public class VirksomhedsIndsatsImpersonatedTestContext : ImpersonatedTestContextBase<VirksomhedsIndsatsFacades>
    {
        public VirksomhedsIndsatsImpersonatedTestContext(VirksomhedsIndsatsFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x => x.VirksomhedsIndsats, eventMonitor, correlationIdCollector)
        {
        }
    }
}
