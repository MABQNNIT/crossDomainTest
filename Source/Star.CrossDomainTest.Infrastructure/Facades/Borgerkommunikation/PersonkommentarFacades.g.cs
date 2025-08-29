using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonkommentarFacades
    {
        public PersonkommentarFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new PersonkommentarV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new PersonkommentarV2Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonkommentarV1Facade V1 { get; }
        public PersonkommentarV2Facade V2 { get; }
    }
}
