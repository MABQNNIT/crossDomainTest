using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerBookingTestSetupFacades
    {
        public BorgerBookingTestSetupFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BorgerBookingTestSetupV1Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerBookingTestSetupV1Facade V1 { get; }
    }
}
