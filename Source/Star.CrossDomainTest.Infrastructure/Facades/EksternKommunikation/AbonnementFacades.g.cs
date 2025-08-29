using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AbonnementFacades
    {
        public AbonnementFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new AbonnementV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new AbonnementV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new AbonnementV3Facade(testPerson, securityContext, serviceProvider);
        }

        public AbonnementV1Facade V1 { get; }
        public AbonnementV2Facade V2 { get; }
        public AbonnementV3Facade V3 { get; }
    }
}
