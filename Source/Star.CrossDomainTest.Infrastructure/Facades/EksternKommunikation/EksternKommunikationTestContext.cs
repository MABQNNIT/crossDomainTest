using System;
using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;

public class EksternKommunikationTestContext : TestContextBase<EksternKommunikationImpersonatedTestContext, EksternKommunikationBatchJobFacade>
{
    private readonly ISubscriptionBuilder _subscriptionBuilder;
    protected sealed override string GetConnectionString()
    {
        return Constants.GetConnectionString(true, ContainerEnvironmentBuilder.EksternKommunikation!.Database!);
    }

    protected override IContainer? EventReceiverContainer => ContainerEnvironmentBuilder.EksternKommunikation.EventReceiver;

    public EksternKommunikationTestContext(ITestPerson testPerson, EksternKommunikationBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, IContainerEnvironmentBuilder containerEnvironmentBuilder) 
        : base(testPerson, StarApplication.EksternKommunikation, batchJobFacade, serviceProvider, containerEnvironmentBuilder)
    {
        _subscriptionBuilder = new SubscriptionBuilderFactory().Create(GetConnectionString());
    }

    protected override EksternKommunikationImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new EksternKommunikationImpersonatedTestContext(new EksternKommunikationFacades(testPerson, securityContext, serviceProvider));
    }

    public ISubscriptionBuilder GetSubscriptionBuilder() => _subscriptionBuilder;
}