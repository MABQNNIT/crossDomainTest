using Star.CrossDomainTest.Common.Helpers.TestUtils;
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
            V4 = new BorgerkommunikationStatusV4Facade(testPerson, securityContext, serviceProvider);
            V5 = new BorgerkommunikationStatusV5Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerkommunikationStatusV4Facade V4 { get; }
        public BorgerkommunikationStatusV5Facade V5 { get; }
    }
}
