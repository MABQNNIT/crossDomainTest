namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;

public class EksternKommunikationImpersonatedTestContext : ImpersonatedTestContextBase<EksternKommunikationFacades>
{
    public EksternKommunikationImpersonatedTestContext(EksternKommunikationFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, x => x.EksternKommunikation, eventMonitor, correlationIdCollector)
    {
    }
}