using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdProcessingFacades
    {
        public JobAdProcessingFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V2 = new JobAdProcessingV2Facade(testPerson, securityContext, serviceProvider);
            V3 = new JobAdProcessingV3Facade(testPerson, securityContext, serviceProvider);
        }

        public JobAdProcessingV2Facade V2 { get; }
        public JobAdProcessingV3Facade V3 { get; }
    }
}
