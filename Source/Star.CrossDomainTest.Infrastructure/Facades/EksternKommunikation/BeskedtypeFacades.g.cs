using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedtypeFacades
    {
        public BeskedtypeFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BeskedtypeV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new BeskedtypeV2Facade(testPerson, securityContext, serviceProvider);
        }

        public BeskedtypeV1Facade V1 { get; }
        public BeskedtypeV2Facade V2 { get; }
    }
}
