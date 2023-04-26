using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public class CodeListsFacades
    {
        public CodeListsFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CodeListsV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CodeListsV1Facade V1 { get; }
    }
}
