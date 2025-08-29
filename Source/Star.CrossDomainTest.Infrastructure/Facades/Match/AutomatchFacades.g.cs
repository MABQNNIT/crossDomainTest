using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AutomatchFacades
    {
        public AutomatchFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new AutomatchV1Facade(testPerson, securityContext, serviceProvider);
        }

        public AutomatchV1Facade V1 { get; }
    }
}
