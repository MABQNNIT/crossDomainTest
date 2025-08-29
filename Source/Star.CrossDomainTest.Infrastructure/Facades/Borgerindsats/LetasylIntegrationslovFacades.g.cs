using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class LetasylIntegrationslovFacades
    {
        public LetasylIntegrationslovFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new LetasylIntegrationslovV1Facade(testPerson, securityContext, serviceProvider);
        }

        public LetasylIntegrationslovV1Facade V1 { get; }
    }
}
