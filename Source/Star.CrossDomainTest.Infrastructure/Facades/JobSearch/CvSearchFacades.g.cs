using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CvSearchFacades
    {
        public CvSearchFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvSearchV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CvSearchV1Facade V1 { get; }
    }
}
