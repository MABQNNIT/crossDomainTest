using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerindsatsStatusFacades
    {
        public BorgerindsatsStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BorgerindsatsStatusV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new BorgerindsatsStatusV2Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerindsatsStatusV1Facade V1 { get; }
        public BorgerindsatsStatusV2Facade V2 { get; }
    }
}
