using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CvPresentationFacades
    {
        public CvPresentationFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CvPresentationV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CvPresentationV1Facade V1 { get; }
    }
}
