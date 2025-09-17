using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext
{
    public class BorgerkommunikationImpersonatedTestContext : ImpersonatedTestContextBase<BorgerkommunikationFacades>
    {

        public BorgerkommunikationImpersonatedTestContext(BorgerkommunikationFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
