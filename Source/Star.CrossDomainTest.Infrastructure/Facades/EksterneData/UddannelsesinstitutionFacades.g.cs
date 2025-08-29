using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UddannelsesinstitutionFacades
    {
        public UddannelsesinstitutionFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new UddannelsesinstitutionV1Facade(testPerson, securityContext, serviceProvider);
        }

        public UddannelsesinstitutionV1Facade V1 { get; }
    }
}
