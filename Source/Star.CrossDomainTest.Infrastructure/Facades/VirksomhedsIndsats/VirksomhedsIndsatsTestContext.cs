using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats;

public class VirksomhedsIndsatsTestContext : TestContextBase<VirksomhedsIndsatsImpersonatedTestContext, VirksomhedsIndsatsBatchJobFacade>
{
    public VirksomhedsIndsatsTestContext(TestPerson testPerson, VirksomhedsIndsatsBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder)
        : base(testPerson, StarApplication.Virksomhedsindsats, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
    }

    protected override VirksomhedsIndsatsImpersonatedTestContext Create(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new VirksomhedsIndsatsImpersonatedTestContext(new VirksomhedsIndsatsFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString()
    {
        return ContainerEnvironmentBuilder.VirksomhedsIndsats!.Database!.GetConnectionString(true);
    }

    protected override IContainer? EventReceiverContainer => throw new NotImplementedException();
}