using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobordreFacades
    {
        public JobordreFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobordreV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new JobordreV2Facade(testPerson, securityContext, serviceProvider);
        }

        public JobordreV1Facade V1 { get; }
        public JobordreV2Facade V2 { get; }
    }
}
