using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class JoboenskeFacades
    {
        public JoboenskeFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JoboenskeV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JoboenskeV1Facade V1 { get; }
    }
}
