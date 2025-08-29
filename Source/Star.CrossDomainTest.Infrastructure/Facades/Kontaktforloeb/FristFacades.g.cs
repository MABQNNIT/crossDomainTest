using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class FristFacades
    {
        public FristFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new FristV1Facade(testPerson, securityContext, serviceProvider);
        }

        public FristV1Facade V1 { get; }
    }
}
