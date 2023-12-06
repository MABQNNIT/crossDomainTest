using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    public class KontaktforloebImpersonatedTestContext : ImpersonatedTestContextBase<KontaktforloebFacades>
    {
        public KontaktforloebImpersonatedTestContext(KontaktforloebFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, eventMonitor, correlationIdCollector)
        {
        }
    }
}
