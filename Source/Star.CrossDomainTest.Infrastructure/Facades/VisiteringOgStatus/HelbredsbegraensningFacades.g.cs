using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class HelbredsbegraensningFacades
    {
        public HelbredsbegraensningFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new HelbredsbegraensningV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new HelbredsbegraensningV2Facade(testPerson, securityContext, serviceProvider);
        }

        public HelbredsbegraensningV1Facade V1 { get; }
        public HelbredsbegraensningV2Facade V2 { get; }
    }
}
