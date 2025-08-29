using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext;

public class EksternKommunikationImpersonatedTestContext : ImpersonatedTestContextBase<EksternKommunikationFacades>
{
    public EksternKommunikationImpersonatedTestContext(EksternKommunikationFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}