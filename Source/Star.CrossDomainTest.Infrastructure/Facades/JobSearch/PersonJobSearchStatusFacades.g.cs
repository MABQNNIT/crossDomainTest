using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonJobSearchStatusFacades
    {
        public PersonJobSearchStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new PersonJobSearchStatusV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new PersonJobSearchStatusV3Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonJobSearchStatusV2Facade V2 { get; }
        public PersonJobSearchStatusV3Facade V3 { get; }
    }
}
