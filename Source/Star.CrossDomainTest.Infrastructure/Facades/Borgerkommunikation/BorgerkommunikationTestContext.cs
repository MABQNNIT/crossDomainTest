using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;
using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public class BorgerkommunikationTestContext : TestContextBase<BorgerkommunikationImpersonatedTestContext, BorgerkommunikationBatchJobFacade>
{
    public BorgerkommunikationTestContext(TestPerson testPerson, BorgerkommunikationBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Borgerkommunikation, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override BorgerkommunikationImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new BorgerkommunikationImpersonatedTestContext(new BorgerkommunikationFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Borgerkommunikation!.Database!.GetConnectionString(true);
    }

    protected override IContainer? EventReceiverContainer => throw new NotImplementedException();
}



public class BorgerkommunikationImpersonatedTestContext : ImpersonatedTestContextBase<BorgerkommunikationFacades>
{
    public BorgerkommunikationImpersonatedTestContext(BorgerkommunikationFacades facades) : base(facades)
    {
    }
}

public class BorgerkommunikationBatchJobFacade : IBatchJobFacade
{
}