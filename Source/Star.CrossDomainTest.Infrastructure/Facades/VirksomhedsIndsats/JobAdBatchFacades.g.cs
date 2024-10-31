using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdBatchFacades
    {
        public JobAdBatchFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobAdBatchV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new JobAdBatchV2Facade(testPerson, securityContext, serviceProvider);
        }

        public JobAdBatchV1Facade V1 { get; }
        public JobAdBatchV2Facade V2 { get; }
    }
}
