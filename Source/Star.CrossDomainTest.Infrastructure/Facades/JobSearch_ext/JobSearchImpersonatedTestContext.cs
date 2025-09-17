using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchImpersonatedTestContext : ImpersonatedTestContextBase<JobSearchFacades>
{
    public JobSearchImpersonatedTestContext(JobSearchFacades facades, IContainerEnvironment environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, eventMonitor, correlationIdCollector)
    {
    }
}