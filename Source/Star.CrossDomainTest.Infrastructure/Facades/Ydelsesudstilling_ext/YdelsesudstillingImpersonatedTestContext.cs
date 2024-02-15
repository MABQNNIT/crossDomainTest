using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext
{
    public class YdelsesudstillingImpersonatedTestContext : ImpersonatedTestContextBase<YdelsesudstillingFacades>
    {
        public YdelsesudstillingImpersonatedTestContext(YdelsesudstillingFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
