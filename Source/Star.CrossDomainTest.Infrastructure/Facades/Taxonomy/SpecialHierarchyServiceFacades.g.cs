using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class SpecialHierarchyServiceFacades
    {
        public SpecialHierarchyServiceFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new SpecialHierarchyServiceV1Facade(testPerson, securityContext, serviceProvider);
        }

        public SpecialHierarchyServiceV1Facade V1 { get; }
    }
}
