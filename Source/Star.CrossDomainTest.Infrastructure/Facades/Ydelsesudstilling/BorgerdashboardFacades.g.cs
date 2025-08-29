using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerdashboardFacades
    {
        public BorgerdashboardFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BorgerdashboardV1Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerdashboardV1Facade V1 { get; }
    }
}
