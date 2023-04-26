using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class LetAsylCvFacades
    {
        public LetAsylCvFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new LetAsylCvV1Facade(testPerson, securityContext, serviceProvider);
        }

        public LetAsylCvV1Facade V1 { get; }
    }
}
