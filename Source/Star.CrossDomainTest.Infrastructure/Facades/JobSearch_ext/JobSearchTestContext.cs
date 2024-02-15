using static Star.CrossDomainTest.Infrastructure.Helpers.TestUtils.TestExecutor;

using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(TestContextArgs<JobSearchBatchJobFacade> args) : base(args)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider), Environment, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return Environment.JobSearch!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => Environment.JobSearch.GetEventReceiverContainers();
}