using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VisiteringOgStatusStatusFacades
    {
        public VisiteringOgStatusStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new VisiteringOgStatusStatusV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new VisiteringOgStatusStatusV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new VisiteringOgStatusStatusV3Facade(testPerson, securityContext, serviceProvider);
        }

        public VisiteringOgStatusStatusV1Facade V1 { get; }
        public VisiteringOgStatusStatusV2Facade V2 { get; }
        public VisiteringOgStatusStatusV3Facade V3 { get; }
    }
}
