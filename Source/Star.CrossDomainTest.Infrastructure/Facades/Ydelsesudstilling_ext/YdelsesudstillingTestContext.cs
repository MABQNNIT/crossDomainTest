using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling_ext;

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
        return new YdelsesudstillingImpersonatedTestContext(new YdelsesudstillingFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.Ydelsesudstilling!.Database!.GetConnectionString();
    }
}