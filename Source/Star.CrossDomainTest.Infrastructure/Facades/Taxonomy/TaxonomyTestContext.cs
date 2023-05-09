using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using DotNet.Testcontainers.Containers;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;

public class TaxonomyTestContext : TestContextBase<TaxonomyImpersonatedTestContext, TaxonomyBatchJobFacade>
{

    public TaxonomyTestContext(ITestPerson testPerson, TaxonomyBatchJobFacade batchJobFacade, IServiceProvider serviceProvider, ContainerEnvironmentBuilder containerEnvironmentBuilder, ContainerEnvironment containerEnvironment) 
        : base(testPerson, StarApplication.Taxonomy, batchJobFacade, serviceProvider, containerEnvironmentBuilder, containerEnvironment)
    {
    }

    protected override TaxonomyImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
    {
        return new TaxonomyImpersonatedTestContext(new TaxonomyFacades(testPerson, securityContext, serviceProvider));
    }

    protected override string GetConnectionString() => throw new NotImplementedException();

    protected override IContainer? EventReceiverContainer => null;
}