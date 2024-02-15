using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext;

public class BorgerinsdatsTestContext : TestContextBase<BorgerindsatsImpersonatedTestContext, BorgerindsatsBatchJobFacade>
{
    public BorgerinsdatsTestContext(TestContextArgs<BorgerindsatsBatchJobFacade> args)
        : base(args)
    {
    }

    protected override BorgerindsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new BorgerindsatsImpersonatedTestContext(new BorgerindsatsFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Borgerindsats!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.Borgerindsats.GetEventReceiverContainers();
}