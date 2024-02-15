using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Facades.Komposit;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext;

public class KompositTestContext : TestContextBase<KompositImpersonatedTestContext, KompositBatchJobFacade>
{
    public KompositTestContext(TestContextArgs<KompositBatchJobFacade> args)
        : base(args)
    {
    }

    protected override KompositImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new KompositImpersonatedTestContext(new KompositFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Match!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.Match.GetEventReceiverContainers();
}