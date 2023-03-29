using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V2
{
    public class JobSearchV2Facades
    {
        public JobSearchV2Facades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Cv = new CvV2Facade(testPerson, securityContext, serviceProvider);
        }

        public CvV2Facade Cv { get; }
    }
}