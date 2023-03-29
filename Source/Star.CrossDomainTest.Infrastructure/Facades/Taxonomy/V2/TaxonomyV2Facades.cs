using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy.V2
{
    public class TaxonomyV2Facades
    {
        public TaxonomyV2Facades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            EscoStar = new EscoStarV2Facade(testPerson, securityContext, serviceProvider);
        }

        public EscoStarV2Facade EscoStar { get; }
    }
}