using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Facades.Match;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext;

public class MatchTestContext : TestContextBase<MatchImpersonatedTestContext, MatchBatchJobFacade>
{
    public MatchTestContext(TestContextArgs<MatchBatchJobFacade> args)
        : base(args)
    {
    }

    protected override MatchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new MatchImpersonatedTestContext(new MatchFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Match!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.Match.GetEventReceiverContainers();
}