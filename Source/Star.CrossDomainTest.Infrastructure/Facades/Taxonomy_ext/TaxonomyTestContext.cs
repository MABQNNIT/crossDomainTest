using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyTestContext : TestContextBase<TaxonomyImpersonatedTestContext, TaxonomyBatchJobFacade>
{

    public TaxonomyTestContext(TestContextArgs<TaxonomyBatchJobFacade> args)
        : base(args)
    {
    }

    protected override TaxonomyImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new TaxonomyImpersonatedTestContext(new TaxonomyFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Taxonomy!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Enumerable.Empty<EventReceiverContainer?>();
}