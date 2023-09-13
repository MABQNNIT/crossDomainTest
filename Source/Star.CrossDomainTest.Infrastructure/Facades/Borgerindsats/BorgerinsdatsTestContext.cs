using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats;

public class BorgerinsdatsTestContext : TestContextBase<BorgerindsatsImpersonatedTestContext, BorgerindsatsBatchJobFacade>
{
    public BorgerinsdatsTestContext(TestPerson testPerson, BorgerindsatsBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override BorgerindsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new BorgerindsatsImpersonatedTestContext(new BorgerindsatsFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Borgerindsats!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.Borgerindsats.GetEventReceiverContainers();
}