namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchImpersonatedTestContext : ImpersonatedTestContextBase<JobSearchFacades>
{
    public JobSearchImpersonatedTestContext(JobSearchFacades facades, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor, ICorrelationIdCollector correlationIdCollector)
        : base(facades, environment, x => x.JobSearch, eventMonitor, correlationIdCollector)
    {
    }
}