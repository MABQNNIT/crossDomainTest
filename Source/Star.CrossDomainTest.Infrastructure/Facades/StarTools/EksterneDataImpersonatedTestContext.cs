using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.StarTools;

public class StarToolsImpersonatedTestContext : ImpersonatedTestContextBase<StarToolsFacades>
{
    public StarToolsImpersonatedTestContext(StarToolsFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}