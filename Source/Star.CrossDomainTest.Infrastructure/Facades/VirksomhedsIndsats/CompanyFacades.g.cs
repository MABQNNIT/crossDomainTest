using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CompanyFacades
    {
        public CompanyFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CompanyV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new CompanyV2Facade(testPerson, securityContext, serviceProvider);
        }

        public CompanyV1Facade V1 { get; }
        public CompanyV2Facade V2 { get; }
    }
}
