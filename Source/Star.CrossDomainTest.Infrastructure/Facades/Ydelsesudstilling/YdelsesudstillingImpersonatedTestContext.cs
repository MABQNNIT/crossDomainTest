namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    public class YdelsesudstillingImpersonatedTestContext : ImpersonatedTestContextBase<YdelsesudstillingFacades>
    {
        public YdelsesudstillingImpersonatedTestContext(YdelsesudstillingFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x => x.Ydelsesudstilling, eventMonitor, correlationIdCollector)
        {
        }
    }
}
