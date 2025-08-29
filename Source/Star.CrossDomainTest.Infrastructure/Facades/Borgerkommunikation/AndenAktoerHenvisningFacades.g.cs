using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AndenAktoerHenvisningFacades
    {
        public AndenAktoerHenvisningFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new AndenAktoerHenvisningV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new AndenAktoerHenvisningV2Facade(testPerson, securityContext, serviceProvider);
        }

        public AndenAktoerHenvisningV1Facade V1 { get; }
        public AndenAktoerHenvisningV2Facade V2 { get; }
    }
}
