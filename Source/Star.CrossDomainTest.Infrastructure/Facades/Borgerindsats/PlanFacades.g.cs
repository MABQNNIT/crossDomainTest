using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PlanFacades
    {
        public PlanFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new PlanV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new PlanV2Facade(testPerson, securityContext, serviceProvider);
        }

        public PlanV1Facade V1 { get; }
        public PlanV2Facade V2 { get; }
    }
}
