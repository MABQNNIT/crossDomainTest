using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using System.Collections.Generic;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(TestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder) 
        : base(testPerson, StarApplication.JobSearch, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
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
        ContainerEnvironmentBuilder.JobSearch!.EksterneDataEventReceiver
    };
}