using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedFacades
    {
        public BeskedFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BeskedV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new BeskedV2Facade(testPerson, securityContext, serviceProvider);
        }

        public BeskedV1Facade V1 { get; }
        public BeskedV2Facade V2 { get; }
    }
}
