using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VirksomhedsordningFacades
    {
        public VirksomhedsordningFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new VirksomhedsordningV1Facade(testPerson, securityContext, serviceProvider);
        }

        public VirksomhedsordningV1Facade V1 { get; }
    }
}
