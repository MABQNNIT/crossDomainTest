using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerkommunikationStatusFacades
    {
        public BorgerkommunikationStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BorgerkommunikationStatusV1Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerkommunikationStatusV1Facade V1 { get; }
    }
}
