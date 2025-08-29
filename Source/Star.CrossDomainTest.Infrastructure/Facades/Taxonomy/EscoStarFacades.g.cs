using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EscoStarFacades
    {
        public EscoStarFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new EscoStarV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new EscoStarV2Facade(testPerson, securityContext, serviceProvider);
        }

        public EscoStarV1Facade V1 { get; }
        public EscoStarV2Facade V2 { get; }
    }
}
