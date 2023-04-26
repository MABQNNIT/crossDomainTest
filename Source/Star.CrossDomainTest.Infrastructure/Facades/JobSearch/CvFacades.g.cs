using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CvFacades
    {
        public CvFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new CvV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new CvV3Facade(testPerson, securityContext, serviceProvider);
        }

        public CvV2Facade V2 { get; }
        public CvV3Facade V3 { get; }
    }
}
