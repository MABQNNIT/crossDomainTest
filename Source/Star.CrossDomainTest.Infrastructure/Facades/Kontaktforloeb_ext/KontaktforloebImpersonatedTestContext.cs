using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb_ext
{
    public class KontaktforloebImpersonatedTestContext : ImpersonatedTestContextBase<KontaktforloebFacades>
    {
        public KontaktforloebImpersonatedTestContext(KontaktforloebFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
