using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling;

public class YdelsesudstillingTestContext : TestContextBase<YdelsesudstillingImpersonatedTestContext, YdelsesudstillingBatchJobFacade>
{
    public YdelsesudstillingTestContext(TestContextArgs<YdelsesudstillingBatchJobFacade> args)
        : base(args)
    {
    }

    protected override YdelsesudstillingImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new YdelsesudstillingImpersonatedTestContext(new YdelsesudstillingFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Ydelsesudstilling!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.Ydelsesudstilling.GetEventReceiverContainers();
}