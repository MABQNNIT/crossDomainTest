using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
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
            Company = new CompanyFacades(testPerson, securityContext, serviceProvider);
            CompanyContact = new CompanyContactFacades(testPerson, securityContext, serviceProvider);
            CompanyLogin = new CompanyLoginFacades(testPerson, securityContext, serviceProvider);
            CompanyLoginInfo = new CompanyLoginInfoFacades(testPerson, securityContext, serviceProvider);
            CompanyProductionUnit = new CompanyProductionUnitFacades(testPerson, securityContext, serviceProvider);
            ContactPerson = new ContactPersonFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            EmailTemplate = new EmailTemplateFacades(testPerson, securityContext, serviceProvider);
            FindJob = new FindJobFacades(testPerson, securityContext, serviceProvider);
            ForbiddenWord = new ForbiddenWordFacades(testPerson, securityContext, serviceProvider);
            JobAd = new JobAdFacades(testPerson, securityContext, serviceProvider);
            JobAdApproval = new JobAdApprovalFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalFurtherProcessingTemplate = new JobAdApprovalFurtherProcessingTemplateFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalIllegalWord = new JobAdApprovalIllegalWordFacades(testPerson, securityContext, serviceProvider);
            JobAdBatch = new JobAdBatchFacades(testPerson, securityContext, serviceProvider);
            JobAdProcessing = new JobAdProcessingFacades(testPerson, securityContext, serviceProvider);
            Jobannonce = new JobannonceFacades(testPerson, securityContext, serviceProvider);
            JobOrder = new JobOrderFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            ProductionUnit = new ProductionUnitFacades(testPerson, securityContext, serviceProvider);
            Virksomhedskonto = new VirksomhedskontoFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public CompanyFacades Company { get; }
        public CompanyContactFacades CompanyContact { get; }
        public CompanyLoginFacades CompanyLogin { get; }
        public CompanyLoginInfoFacades CompanyLoginInfo { get; }
        public CompanyProductionUnitFacades CompanyProductionUnit { get; }
        public ContactPersonFacades ContactPerson { get; }
        public DynamicTextFacades DynamicText { get; }
        public EmailTemplateFacades EmailTemplate { get; }
        public FindJobFacades FindJob { get; }
        public ForbiddenWordFacades ForbiddenWord { get; }
        public JobAdFacades JobAd { get; }
        public JobAdApprovalFacades JobAdApproval { get; }
        public JobAdApprovalFurtherProcessingTemplateFacades JobAdApprovalFurtherProcessingTemplate { get; }
        public JobAdApprovalIllegalWordFacades JobAdApprovalIllegalWord { get; }
        public JobAdBatchFacades JobAdBatch { get; }
        public JobAdProcessingFacades JobAdProcessing { get; }
        public JobannonceFacades Jobannonce { get; }
        public JobOrderFacades JobOrder { get; }
        public PersonStatusFacades PersonStatus { get; }
        public ProductionUnitFacades ProductionUnit { get; }
        public VirksomhedskontoFacades Virksomhedskonto { get; }
    }
}
