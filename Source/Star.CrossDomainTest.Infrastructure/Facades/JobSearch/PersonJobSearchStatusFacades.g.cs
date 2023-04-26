using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class PersonJobSearchStatusFacades
    {
        public PersonJobSearchStatusFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new PersonJobSearchStatusV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new PersonJobSearchStatusV3Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonJobSearchStatusV2Facade V2 { get; }
        public PersonJobSearchStatusV3Facade V3 { get; }
    }
}
