using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonVisiteringServiceFacades
    {
        public PersonVisiteringServiceFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new PersonVisiteringServiceV1Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonVisiteringServiceV1Facade V1 { get; }
    }
}
