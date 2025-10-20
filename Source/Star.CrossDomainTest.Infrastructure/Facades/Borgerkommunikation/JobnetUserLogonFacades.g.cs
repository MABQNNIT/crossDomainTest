using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobnetUserLogonFacades
    {
        public JobnetUserLogonFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobnetUserLogonV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JobnetUserLogonV1Facade V1 { get; }
    }
}
