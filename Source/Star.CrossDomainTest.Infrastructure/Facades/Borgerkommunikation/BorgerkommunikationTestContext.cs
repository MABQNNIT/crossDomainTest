using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation;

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

    protected override IEnumerable<EventReceiverContainer?> EventReceiverContainers => new[]
    {
        ContainerEnvironmentBuilder.Borgerkommunikation!.EventReceiverEksterneData,
        ContainerEnvironmentBuilder.Borgerkommunikation!.EventReceiverVisiteringOgStatus,
        ContainerEnvironmentBuilder.Borgerkommunikation!.EventReceiverBorgerindsats
    };
}