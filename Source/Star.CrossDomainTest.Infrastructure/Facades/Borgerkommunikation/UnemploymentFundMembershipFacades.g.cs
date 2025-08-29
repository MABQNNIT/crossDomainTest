using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UnemploymentFundMembershipFacades
    {
        public UnemploymentFundMembershipFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new UnemploymentFundMembershipV1Facade(testPerson, securityContext, serviceProvider);
        }

        public UnemploymentFundMembershipV1Facade V1 { get; }
    }
}
