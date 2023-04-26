using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CvSoegeFacades
    {
        public CvSoegeFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvSoegeV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CvSoegeV1Facade V1 { get; }
    }
}
