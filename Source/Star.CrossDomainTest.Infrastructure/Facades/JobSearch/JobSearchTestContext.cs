namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(TestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder) 
        : base(testPerson, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.JobSearch!.Database!.GetConnectionString(true);
    }

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.JobSearch!.VisiteringOgStatusEventReceiver,
        ContainerEnvironmentBuilder.JobSearch!.TaxonomyEventReceiver,
        ContainerEnvironmentBuilder.JobSearch!.BorgerIndsatsEventReceiver,
        ContainerEnvironmentBuilder.JobSearch!.BorgerKommunikationEventReceiver
    };
}