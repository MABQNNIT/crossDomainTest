using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ProduktionsenhedFacades
    {
        public ProduktionsenhedFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new ProduktionsenhedV1Facade(testPerson, securityContext, serviceProvider);
        }

        public ProduktionsenhedV1Facade V1 { get; }
    }
}
