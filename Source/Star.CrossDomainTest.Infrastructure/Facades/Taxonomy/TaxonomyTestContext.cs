using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    public class TaxonomyTestContext : TestContextBase<TaxonomyImpersonatedTestContext, TaxonomyBatchJobFacade>
    {
        public TaxonomyTestContext(ITestPerson testPerson, TaxonomyBatchJobFacade batchJobFacade, IServiceProvider serviceProvider) : base(testPerson, StarApplication.Taxonomy, batchJobFacade, serviceProvider)
        {
        }

        protected override TaxonomyImpersonatedTestContext Create(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            return new TaxonomyImpersonatedTestContext(new TaxonomyFacades(testPerson, securityContext, serviceProvider));
        }

        protected override string GetConnectionString() => throw new NotImplementedException();
    }
}