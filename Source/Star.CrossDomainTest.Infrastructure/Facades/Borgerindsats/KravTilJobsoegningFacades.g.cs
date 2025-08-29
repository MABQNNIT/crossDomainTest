using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KravTilJobsoegningFacades
    {
        public KravTilJobsoegningFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new KravTilJobsoegningV1Facade(testPerson, securityContext, serviceProvider);
        }

        public KravTilJobsoegningV1Facade V1 { get; }
    }
}
