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
            CompanyProductionUnit = new CompanyProductionUnitFacades(testPerson, securityContext, serviceProvider);
            Emailskabelon = new EmailskabelonFacades(testPerson, securityContext, serviceProvider);
            FindJob = new FindJobFacades(testPerson, securityContext, serviceProvider);
            ForbudtOrd = new ForbudtOrdFacades(testPerson, securityContext, serviceProvider);
            JobAdApproval = new JobAdApprovalFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalFurtherProcessingTemplate = new JobAdApprovalFurtherProcessingTemplateFacades(testPerson, securityContext, serviceProvider);
            JobAdApprovalIllegalWord = new JobAdApprovalIllegalWordFacades(testPerson, securityContext, serviceProvider);
            JobAdBatch = new JobAdBatchFacades(testPerson, securityContext, serviceProvider);
            Jobannonce = new JobannonceFacades(testPerson, securityContext, serviceProvider);
            JobannonceBatch = new JobannonceBatchFacades(testPerson, securityContext, serviceProvider);
            Jobannoncegodkendelse = new JobannoncegodkendelseFacades(testPerson, securityContext, serviceProvider);
            Jobordre = new JobordreFacades(testPerson, securityContext, serviceProvider);
            Kontaktperson = new KontaktpersonFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            Produktionsenhed = new ProduktionsenhedFacades(testPerson, securityContext, serviceProvider);
            Virksomhed = new VirksomhedFacades(testPerson, securityContext, serviceProvider);
            Virksomhedskonto = new VirksomhedskontoFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public CompanyFacades Company { get; }
        public CompanyContactFacades CompanyContact { get; }
        public CompanyProductionUnitFacades CompanyProductionUnit { get; }
        public EmailskabelonFacades Emailskabelon { get; }
        public FindJobFacades FindJob { get; }
        public ForbudtOrdFacades ForbudtOrd { get; }
        public JobAdApprovalFacades JobAdApproval { get; }
        public JobAdApprovalFurtherProcessingTemplateFacades JobAdApprovalFurtherProcessingTemplate { get; }
        public JobAdApprovalIllegalWordFacades JobAdApprovalIllegalWord { get; }
        public JobAdBatchFacades JobAdBatch { get; }
        public JobannonceFacades Jobannonce { get; }
        public JobannonceBatchFacades JobannonceBatch { get; }
        public JobannoncegodkendelseFacades Jobannoncegodkendelse { get; }
        public JobordreFacades Jobordre { get; }
        public KontaktpersonFacades Kontaktperson { get; }
        public PersonStatusFacades PersonStatus { get; }
        public ProduktionsenhedFacades Produktionsenhed { get; }
        public VirksomhedFacades Virksomhed { get; }
        public VirksomhedskontoFacades Virksomhedskonto { get; }
    }
}
