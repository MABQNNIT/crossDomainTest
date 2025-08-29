using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EuresJvFacades
    {
        public EuresJvFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new EuresJvV1Facade(testPerson, securityContext, serviceProvider);
        }

        public EuresJvV1Facade V1 { get; }
    }
}
