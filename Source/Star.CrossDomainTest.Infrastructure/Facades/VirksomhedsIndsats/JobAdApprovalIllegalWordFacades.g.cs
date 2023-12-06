using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalIllegalWordFacades
    {
        public JobAdApprovalIllegalWordFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobAdApprovalIllegalWordV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JobAdApprovalIllegalWordV1Facade V1 { get; }
    }
}
