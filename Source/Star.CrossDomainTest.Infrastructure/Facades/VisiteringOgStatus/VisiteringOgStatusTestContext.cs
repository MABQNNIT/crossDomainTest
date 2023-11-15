using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus;

public class VisiteringOgStatusTestContext : TestContextBase<VisiteringOgStatusImpersonatedTestContext, VisiteringOgStatusBatchJobFacade>
{
    public VisiteringOgStatusTestContext(TestContextArgs<VisiteringOgStatusBatchJobFacade> args)
        : base(args)
    {
    }

    protected override VisiteringOgStatusImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new VisiteringOgStatusImpersonatedTestContext(new VisiteringOgStatusFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.VisiteringOgStatus!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.VisiteringOgStatus.GetEventReceiverContainers();
}