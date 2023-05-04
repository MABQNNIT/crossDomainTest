using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(ITestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, ContainerEnvironmentBuilder containerEnvironmentBuilder) 
        : base(testPerson, StarApplication.JobSearch, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return Constants.GetJobSearchUserConnectionString(true, ContainerEnvironmentBuilder.JobSearch!.Database!);
    }
}