using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CountryInformationFacades
    {
        public CountryInformationFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new CountryInformationV1Facade(testPerson, securityContext, serviceProvider);
        }

        public CountryInformationV1Facade V1 { get; }
    }
}
