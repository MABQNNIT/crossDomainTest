using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AktivitetFacades
    {
        public AktivitetFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new AktivitetV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new AktivitetV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new AktivitetV3Facade(testPerson, securityContext, serviceProvider);
        }

        public AktivitetV1Facade V1 { get; }
        public AktivitetV2Facade V2 { get; }
        public AktivitetV3Facade V3 { get; }
    }
}
