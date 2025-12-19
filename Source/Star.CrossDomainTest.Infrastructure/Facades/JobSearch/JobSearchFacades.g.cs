using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobSearchFacades : IFacades
    {
        public JobSearchFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Cv = new CvFacades(testPerson, securityContext, serviceProvider);
            CvPresentation = new CvPresentationFacades(testPerson, securityContext, serviceProvider);
            CvSoege = new CvSoegeFacades(testPerson, securityContext, serviceProvider);
            CvWorkflow = new CvWorkflowFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            Joblog = new JoblogFacades(testPerson, securityContext, serviceProvider);
            Joboenske = new JoboenskeFacades(testPerson, securityContext, serviceProvider);
            LetAsylCv = new LetAsylCvFacades(testPerson, securityContext, serviceProvider);
            PersonJobSearchStatus = new PersonJobSearchStatusFacades(testPerson, securityContext, serviceProvider);
            Rejseplan = new RejseplanFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public CvFacades Cv { get; }
        public CvPresentationFacades CvPresentation { get; }
        public CvSoegeFacades CvSoege { get; }
        public CvWorkflowFacades CvWorkflow { get; }
        public DynamicTextFacades DynamicText { get; }
        public JoblogFacades Joblog { get; }
        public JoboenskeFacades Joboenske { get; }
        public LetAsylCvFacades LetAsylCv { get; }
        public PersonJobSearchStatusFacades PersonJobSearchStatus { get; }
        public RejseplanFacades Rejseplan { get; }
    }
}
