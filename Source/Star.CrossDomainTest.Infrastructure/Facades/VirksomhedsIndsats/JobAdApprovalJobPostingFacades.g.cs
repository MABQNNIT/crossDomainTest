using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalJobPostingFacades
    {
        public JobAdApprovalJobPostingFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new JobAdApprovalJobPostingV1Facade(testPerson, securityContext, serviceProvider);
        }

        public JobAdApprovalJobPostingV1Facade V1 { get; }
    }
}
