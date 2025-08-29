using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class IndkaldelseFacades
    {
        public IndkaldelseFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new IndkaldelseV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new IndkaldelseV2Facade(testPerson, securityContext, serviceProvider);
        }

        public IndkaldelseV1Facade V1 { get; }
        public IndkaldelseV2Facade V2 { get; }
    }
}
