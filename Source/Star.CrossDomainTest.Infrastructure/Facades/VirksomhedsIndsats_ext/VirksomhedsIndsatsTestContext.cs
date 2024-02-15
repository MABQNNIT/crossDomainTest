using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats_ext;

public class VirksomhedsIndsatsTestContext : TestContextBase<VirksomhedsIndsatsImpersonatedTestContext, VirksomhedsIndsatsBatchJobFacade>
{
    public VirksomhedsIndsatsTestContext(TestContextArgs<VirksomhedsIndsatsBatchJobFacade> args)
        : base(args)
    {
    }

    protected override VirksomhedsIndsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new VirksomhedsIndsatsImpersonatedTestContext(new VirksomhedsIndsatsFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.VirksomhedsIndsats!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.VirksomhedsIndsats.GetEventReceiverContainers();
}