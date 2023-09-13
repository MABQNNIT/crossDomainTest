namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

public class TaxonomyImpersonatedTestContext : ImpersonatedTestContextBase<TaxonomyFacades>
{
    public TaxonomyImpersonatedTestContext(TaxonomyFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, x => x.Taxonomy, eventMonitor, correlationIdCollector)
    {
    }
}