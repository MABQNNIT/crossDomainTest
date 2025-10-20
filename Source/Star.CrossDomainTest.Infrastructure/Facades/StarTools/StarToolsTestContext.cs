using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtil;

namespace Star.CrossDomainTest.Infrastructure.Facades.StarTools;

public class StarToolsTestContext : TestContextBase<StarToolsImpersonatedTestContext, StarToolsBatchJobFacade>
{
    protected override string GetConnectionString()
    {
        return Environment.EksterneData.Database.GetConnectionString();
    }

    public StarToolsTestContext(TestContextArgs<StarToolsBatchJobFacade> args)
        : base(args)
    {
    }

    protected override StarToolsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new StarToolsImpersonatedTestContext(new StarToolsFacades(), Environment, eventMonitor, correlationIdCollector);
    }
}