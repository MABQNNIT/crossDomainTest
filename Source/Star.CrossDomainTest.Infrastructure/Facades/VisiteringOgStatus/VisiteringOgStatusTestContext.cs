using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus;

public class VisiteringOgStatusTestContext : TestContextBase<VisiteringOgStatusImpersonatedTestContext, VisiteringOgStatusBatchJobFacade>
{
    public VisiteringOgStatusTestContext(TestPerson testPerson, VisiteringOgStatusBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override VisiteringOgStatusImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new VisiteringOgStatusImpersonatedTestContext(new VisiteringOgStatusFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.VisiteringOgStatus!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.VisiteringOgStatus.GetEventReceiverContainers();
}