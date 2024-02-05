using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalFacades
    {
        public JobAdApprovalFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobAdApprovalV1Facade(testPerson, securityContext, serviceProvider);
            V2 = new JobAdApprovalV2Facade(testPerson, securityContext, serviceProvider);
        }

        public JobAdApprovalV1Facade V1 { get; }
        public JobAdApprovalV2Facade V2 { get; }
    }
}
