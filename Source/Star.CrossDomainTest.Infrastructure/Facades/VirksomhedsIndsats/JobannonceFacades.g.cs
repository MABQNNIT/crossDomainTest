using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannonceFacades
    {
        public JobannonceFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobannonceV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new JobannonceV2Facade(testPerson, securityContext, serviceProvider);
        }

        public JobannonceV1Facade V1 { get; }
        public JobannonceV2Facade V2 { get; }
    }
}
