using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IllnessRecoveryInformationFacades
    {
        public IllnessRecoveryInformationFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new IllnessRecoveryInformationV1Facade(testPerson, securityContext, serviceProvider);
        }

        public IllnessRecoveryInformationV1Facade V1 { get; }
    }
}
