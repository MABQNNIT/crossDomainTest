using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CvSoegeServiceFacades
    {
        public CvSoegeServiceFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvSoegeServiceV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CvSoegeServiceV1Facade V1 { get; }
    }
}
