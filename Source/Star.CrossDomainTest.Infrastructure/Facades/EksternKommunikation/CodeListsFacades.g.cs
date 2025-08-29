using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CodeListsFacades
    {
        public CodeListsFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CodeListsV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new CodeListsV2Facade(testPerson, securityContext, serviceProvider);
        }

        public CodeListsV1Facade V1 { get; }
        public CodeListsV2Facade V2 { get; }
    }
}
