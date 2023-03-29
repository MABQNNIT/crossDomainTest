using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy.V2;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    public class TaxonomyFacades : IFacades
    {
        public TaxonomyFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new TaxonomyV2Facades(testPerson, securityContext, serviceProvider);
        }

        public TaxonomyV2Facades V2 { get; }
    }
}