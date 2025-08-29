using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext;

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
        return Environment.VisiteringOgStatus!.Database!.GetConnectionString();
    }
}