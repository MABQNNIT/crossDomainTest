using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(TestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        IEventMonitor eventMonitor = ServiceProvider.GetRequiredService<IEventMonitor>();
        ICorrelationIdCollector correlationIdCollector = ServiceProvider.GetRequiredService<ICorrelationIdCollector>();
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider), ContainerEnvironmentBuilder, eventMonitor, correlationIdCollector);
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.JobSearch!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => ContainerEnvironmentBuilder.JobSearch.GetEventReceiverContainers();
}