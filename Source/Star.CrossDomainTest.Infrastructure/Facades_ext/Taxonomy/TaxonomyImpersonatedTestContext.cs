using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

public class TaxonomyImpersonatedTestContext : ImpersonatedTestContextBase<TaxonomyFacades>
{
    public TaxonomyImpersonatedTestContext(TaxonomyFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}