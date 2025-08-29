using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class MinPlanFacades
    {
        public MinPlanFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new MinPlanV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new MinPlanV2Facade(testPerson, securityContext, serviceProvider);
        }

        public MinPlanV1Facade V1 { get; }
        public MinPlanV2Facade V2 { get; }
    }
}
