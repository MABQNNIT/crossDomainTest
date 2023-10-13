using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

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
        return new TaxonomyImpersonatedTestContext(new TaxonomyFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString() => throw new NotImplementedException();

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Enumerable.Empty<EventReceiverContainer?>();
}