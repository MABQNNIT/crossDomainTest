using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KontaktforloebStatusFacades
    {
        public KontaktforloebStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new KontaktforloebStatusV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new KontaktforloebStatusV2Facade(testPerson, securityContext, serviceProvider);
        }

        public KontaktforloebStatusV1Facade V1 { get; }
        public KontaktforloebStatusV2Facade V2 { get; }
    }
}
