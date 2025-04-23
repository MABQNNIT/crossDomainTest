using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AkassemedlemskabFacades
    {
        public AkassemedlemskabFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new AkassemedlemskabV1Facade(testPerson, securityContext, serviceProvider);
        }

        public AkassemedlemskabV1Facade V1 { get; }
    }
}
