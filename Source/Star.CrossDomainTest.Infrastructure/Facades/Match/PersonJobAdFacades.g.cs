using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonJobAdFacades
    {
        public PersonJobAdFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new PersonJobAdV1Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonJobAdV1Facade V1 { get; }
    }
}
