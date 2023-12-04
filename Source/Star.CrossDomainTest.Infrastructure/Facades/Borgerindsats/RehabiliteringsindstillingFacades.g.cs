using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class RehabiliteringsindstillingFacades
    {
        public RehabiliteringsindstillingFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new RehabiliteringsindstillingV1Facade(testPerson, securityContext, serviceProvider);
        }

        public RehabiliteringsindstillingV1Facade V1 { get; }
    }
}
