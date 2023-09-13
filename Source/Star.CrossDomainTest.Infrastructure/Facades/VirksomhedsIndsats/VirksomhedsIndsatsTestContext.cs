using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats;

public class VirksomhedsIndsatsTestContext : TestContextBase<VirksomhedsIndsatsImpersonatedTestContext, VirksomhedsIndsatsBatchJobFacade>
{
    public VirksomhedsIndsatsTestContext(TestPerson testPerson, VirksomhedsIndsatsBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override VirksomhedsIndsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new VirksomhedsIndsatsImpersonatedTestContext(new VirksomhedsIndsatsFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.VirksomhedsIndsats!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.VirksomhedsIndsats.GetEventReceiverContainers();
}