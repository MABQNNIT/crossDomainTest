using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus;

public class VisiteringOgStatusTestContext : TestContextBase<VisiteringOgStatusImpersonatedTestContext, VisiteringOgStatusBatchJobFacade>
{
    public VisiteringOgStatusTestContext(TestPerson testPerson, VisiteringOgStatusBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.VisiteringOgStatus, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override VisiteringOgStatusImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new VisiteringOgStatusImpersonatedTestContext(new VisiteringOgStatusFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.VisiteringOgStatus!.Database!.GetConnectionString(true);
    }

    protected override IContainer? EventReceiverContainer => throw new NotImplementedException();
}