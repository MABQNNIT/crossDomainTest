using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VirksomhedsIndsatsFacades : IFacades
    {
        public VirksomhedsIndsatsFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Company = new CompanyFacades(testPerson, securityContext, serviceProvider);
            CompanyLogin = new CompanyLoginFacades(testPerson, securityContext, serviceProvider);
            ContactPerson = new ContactPersonFacades(testPerson, securityContext, serviceProvider);
            Cv = new CvFacades(testPerson, securityContext, serviceProvider);
            CvArchive = new CvArchiveFacades(testPerson, securityContext, serviceProvider);
            CvNote = new CvNoteFacades(testPerson, securityContext, serviceProvider);
            CvSearchProfile = new CvSearchProfileFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            EuresCv = new EuresCvFacades(testPerson, securityContext, serviceProvider);
            EuresJv = new EuresJvFacades(testPerson, securityContext, serviceProvider);
            EuresNdcpCv = new EuresNdcpCvFacades(testPerson, securityContext, serviceProvider);
            EuresNdcpJv = new EuresNdcpJvFacades(testPerson, securityContext, serviceProvider);
            ForbiddenWord = new ForbiddenWordFacades(testPerson, securityContext, serviceProvider);
            JobAd = new JobAdFacades(testPerson, securityContext, serviceProvider);
            JobAdProcessing = new JobAdProcessingFacades(testPerson, securityContext, serviceProvider);
            JobOrder = new JobOrderFacades(testPerson, securityContext, serviceProvider);
            Jv = new JvFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            ProductionUnit = new ProductionUnitFacades(testPerson, securityContext, serviceProvider);
            ViewedCv = new ViewedCvFacades(testPerson, securityContext, serviceProvider);
            Virksomhedskonto = new VirksomhedskontoFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public CompanyFacades Company { get; }
        public CompanyLoginFacades CompanyLogin { get; }
        public ContactPersonFacades ContactPerson { get; }
        public CvFacades Cv { get; }
        public CvArchiveFacades CvArchive { get; }
        public CvNoteFacades CvNote { get; }
        public CvSearchProfileFacades CvSearchProfile { get; }
        public DynamicTextFacades DynamicText { get; }
        public EuresCvFacades EuresCv { get; }
        public EuresJvFacades EuresJv { get; }
        public EuresNdcpCvFacades EuresNdcpCv { get; }
        public EuresNdcpJvFacades EuresNdcpJv { get; }
        public ForbiddenWordFacades ForbiddenWord { get; }
        public JobAdFacades JobAd { get; }
        public JobAdProcessingFacades JobAdProcessing { get; }
        public JobOrderFacades JobOrder { get; }
        public JvFacades Jv { get; }
        public PersonStatusFacades PersonStatus { get; }
        public ProductionUnitFacades ProductionUnit { get; }
        public ViewedCvFacades ViewedCv { get; }
        public VirksomhedskontoFacades Virksomhedskonto { get; }
    }
}
