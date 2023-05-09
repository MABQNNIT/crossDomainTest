using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class JobSearchTestContext : TestContextBase<JobSearchImpersonatedTestContext, JobSearchBatchJobFacade>
{
    public JobSearchTestContext(ITestPerson testPerson, JobSearchBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, ContainerEnvironmentBuilder containerEnvironmentBuilder, ContainerEnvironment containerEnvironment) 
        : base(testPerson, StarApplication.JobSearch, batchJobFacade, serviceProvider, containerEnvironmentBuilder, containerEnvironment)
    {
    }

    protected override JobSearchImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new JobSearchImpersonatedTestContext(new JobSearchFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return Constants.GetConnectionString(true, ContainerEnvironmentBuilder.JobSearch!.Database!);
    }

    protected override IContainer? EventReceiverContainer => ContainerEnvironmentBuilder?.JobSearch?.EventReceiver;
}