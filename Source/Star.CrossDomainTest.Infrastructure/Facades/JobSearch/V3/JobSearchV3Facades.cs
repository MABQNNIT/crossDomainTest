using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V3
{
    public class JobSearchV3Facades
    {
        public JobSearchV3Facades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            PersonJobSearchStatus = new PersonJobSearchStatusV3Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonJobSearchStatusV3Facade PersonJobSearchStatus { get; }
    }
}