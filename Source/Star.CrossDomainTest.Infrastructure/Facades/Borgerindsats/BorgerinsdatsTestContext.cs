using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats;

public class BorgerinsdatsTestContext : TestContextBase<BorgerindsatsImpersonatedTestContext, BorgerindsatsBatchJobFacade>
{
    public BorgerinsdatsTestContext(TestPerson testPerson, BorgerindsatsBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Borgerindsats, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override BorgerindsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new BorgerindsatsImpersonatedTestContext(new BorgerindsatsFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.Borgerindsats!.Database!.GetConnectionString(true);
    }

    protected override IContainer? EventReceiverContainer => throw new NotImplementedException();
}