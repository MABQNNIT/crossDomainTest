using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VirksomhedsIndsatsFacades : IFacades
    {
        public VirksomhedsIndsatsFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            FindJob = new FindJobFacades(testPerson, securityContext, serviceProvider);
            IllegalWord = new IllegalWordFacades(testPerson, securityContext, serviceProvider);
            JobAd = new JobAdFacades(testPerson, securityContext, serviceProvider);
            JobAdApproval = new JobAdApprovalFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalFurtherProcessingTemplate = new JobAdApprovalFurtherProcessingTemplateFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalIllegalWord = new JobAdApprovalIllegalWordFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalJobPosting = new JobAdApprovalJobPostingFacades(testPerson, securityContext, serviceProvider);
            JobAdBatch = new JobAdBatchFacades(testPerson, securityContext, serviceProvider);
            JobAdBatchjob = new JobAdBatchjobFacades(testPerson, securityContext, serviceProvider);
            Jobannonce = new JobannonceFacades(testPerson, securityContext, serviceProvider);
            Jobordre = new JobordreFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            Virksomhedskonto = new VirksomhedskontoFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public FindJobFacades FindJob { get; }
        public IllegalWordFacades IllegalWord { get; }
        public JobAdFacades JobAd { get; }
        public JobAdApprovalFacades JobAdApproval { get; }
        public JobAdApprovalFurtherProcessingTemplateFacades JobAdApprovalFurtherProcessingTemplate { get; }
        public JobAdApprovalIllegalWordFacades JobAdApprovalIllegalWord { get; }
        public JobAdApprovalJobPostingFacades JobAdApprovalJobPosting { get; }
        public JobAdBatchFacades JobAdBatch { get; }
        public JobAdBatchjobFacades JobAdBatchjob { get; }
        public JobannonceFacades Jobannonce { get; }
        public JobordreFacades Jobordre { get; }
        public PersonStatusFacades PersonStatus { get; }
        public VirksomhedskontoFacades Virksomhedskonto { get; }
    }
}
