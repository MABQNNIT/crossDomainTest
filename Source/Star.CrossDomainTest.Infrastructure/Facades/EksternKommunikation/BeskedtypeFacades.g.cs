using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedtypeFacades
    {
        public BeskedtypeFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BeskedtypeV1Facade(testPerson, securityContext, serviceProvider);
        }

        public BeskedtypeV1Facade V1 { get; }
    }
}
