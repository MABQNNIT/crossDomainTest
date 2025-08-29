using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerkommunikationStatusFacades
    {
        public BorgerkommunikationStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new BorgerkommunikationStatusV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new BorgerkommunikationStatusV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new BorgerkommunikationStatusV3Facade(testPerson, securityContext, serviceProvider);
            V4 = new BorgerkommunikationStatusV4Facade(testPerson, securityContext, serviceProvider);
            V5 = new BorgerkommunikationStatusV5Facade(testPerson, securityContext, serviceProvider);
        }

        public BorgerkommunikationStatusV1Facade V1 { get; }
        public BorgerkommunikationStatusV2Facade V2 { get; }
        public BorgerkommunikationStatusV3Facade V3 { get; }
        public BorgerkommunikationStatusV4Facade V4 { get; }
        public BorgerkommunikationStatusV5Facade V5 { get; }
    }
}
