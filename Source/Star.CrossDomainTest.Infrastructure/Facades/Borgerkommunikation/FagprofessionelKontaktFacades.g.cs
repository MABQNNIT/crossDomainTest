using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class FagprofessionelKontaktFacades
    {
        public FagprofessionelKontaktFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new FagprofessionelKontaktV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new FagprofessionelKontaktV2Facade(testPerson, securityContext, serviceProvider);
        }

        public FagprofessionelKontaktV1Facade V1 { get; }
        public FagprofessionelKontaktV2Facade V2 { get; }
    }
}
