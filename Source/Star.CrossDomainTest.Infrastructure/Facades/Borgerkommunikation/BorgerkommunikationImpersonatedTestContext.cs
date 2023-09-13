namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    public class BorgerkommunikationImpersonatedTestContext : ImpersonatedTestContextBase<BorgerkommunikationFacades>
    {

        public BorgerkommunikationImpersonatedTestContext(BorgerkommunikationFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x=> x.Borgerkommunikation, eventMonitor, correlationIdCollector)
        {
        }
    }
}
