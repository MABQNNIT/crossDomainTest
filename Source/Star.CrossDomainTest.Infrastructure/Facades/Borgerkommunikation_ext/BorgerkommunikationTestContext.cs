using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext;

public class BorgerkommunikationTestContext : TestContextBase<BorgerkommunikationImpersonatedTestContext, BorgerkommunikationBatchJobFacade>
{
    public BorgerkommunikationTestContext(TestContextArgs<BorgerkommunikationBatchJobFacade> args)
        : base(args)
    {
    }

    protected override BorgerkommunikationImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new BorgerkommunikationImpersonatedTestContext(new BorgerkommunikationFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Borgerkommunikation!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.Borgerkommunikation.GetEventReceiverContainers();
}