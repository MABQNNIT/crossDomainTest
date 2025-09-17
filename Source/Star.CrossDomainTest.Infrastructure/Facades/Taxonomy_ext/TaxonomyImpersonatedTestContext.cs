using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyImpersonatedTestContext : ImpersonatedTestContextBase<TaxonomyFacades>
{
    public TaxonomyImpersonatedTestContext(TaxonomyFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}