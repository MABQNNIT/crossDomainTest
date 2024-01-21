using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannoncegodkendelseFacades
    {
        public JobannoncegodkendelseFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobannoncegodkendelseV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JobannoncegodkendelseV1Facade V1 { get; }
    }
}
