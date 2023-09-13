namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    public class KontaktforloebImpersonatedTestContext : ImpersonatedTestContextBase<KontaktforloebFacades>
    {
        public KontaktforloebImpersonatedTestContext(KontaktforloebFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
            : base(facades, environment, x => x.Kontaktforloeb, eventMonitor, correlationIdCollector)
        {
        }
    }
}
