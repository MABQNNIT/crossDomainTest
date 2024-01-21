using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ForbudtOrdFacades
    {
        public ForbudtOrdFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new ForbudtOrdV1Facade(testPerson, securityContext, serviceProvider);
        }

        public ForbudtOrdV1Facade V1 { get; }
    }
}
