using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IllnessRegistrationFacades
    {
        public IllnessRegistrationFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new IllnessRegistrationV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new IllnessRegistrationV2Facade(testPerson, securityContext, serviceProvider);
        }

        public IllnessRegistrationV1Facade V1 { get; }
        public IllnessRegistrationV2Facade V2 { get; }
    }
}
