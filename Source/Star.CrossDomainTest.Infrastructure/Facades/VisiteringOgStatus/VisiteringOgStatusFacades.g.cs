using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class VisiteringOgStatusFacades : IFacades
    {
        public VisiteringOgStatusFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Absence = new AbsenceFacades(testPerson, securityContext, serviceProvider);
            Aktivitetstillaeg = new AktivitetstillaegFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            Enrollment = new EnrollmentFacades(testPerson, securityContext, serviceProvider);
            Exemption = new ExemptionFacades(testPerson, securityContext, serviceProvider);
            Helbredsbegraensning = new HelbredsbegraensningFacades(testPerson, securityContext, serviceProvider);
            IllnessRecoveryInformation = new IllnessRecoveryInformationFacades(testPerson, securityContext, serviceProvider);
            IllnessRegistration = new IllnessRegistrationFacades(testPerson, securityContext, serviceProvider);
            Metadata = new MetadataFacades(testPerson, securityContext, serviceProvider);
            PersonSearch = new PersonSearchFacades(testPerson, securityContext, serviceProvider);
            PersonVisitering = new PersonVisiteringFacades(testPerson, securityContext, serviceProvider);
            Rules = new RulesFacades(testPerson, securityContext, serviceProvider);
            Sanktion = new SanktionFacades(testPerson, securityContext, serviceProvider);
            Screening = new ScreeningFacades(testPerson, securityContext, serviceProvider);
            SocialAid = new SocialAidFacades(testPerson, securityContext, serviceProvider);
            Underretning = new UnderretningFacades(testPerson, securityContext, serviceProvider);
            VisiteringOgStatusStatus = new VisiteringOgStatusStatusFacades(testPerson, securityContext, serviceProvider);
        }

        public AbsenceFacades Absence { get; }
        public AktivitetstillaegFacades Aktivitetstillaeg { get; }
        public CodeListsFacades CodeLists { get; }
        public DynamicTextFacades DynamicText { get; }
        public EnrollmentFacades Enrollment { get; }
        public ExemptionFacades Exemption { get; }
        public HelbredsbegraensningFacades Helbredsbegraensning { get; }
        public IllnessRecoveryInformationFacades IllnessRecoveryInformation { get; }
        public IllnessRegistrationFacades IllnessRegistration { get; }
        public MetadataFacades Metadata { get; }
        public PersonSearchFacades PersonSearch { get; }
        public PersonVisiteringFacades PersonVisitering { get; }
        public RulesFacades Rules { get; }
        public SanktionFacades Sanktion { get; }
        public ScreeningFacades Screening { get; }
        public SocialAidFacades SocialAid { get; }
        public UnderretningFacades Underretning { get; }
        public VisiteringOgStatusStatusFacades VisiteringOgStatusStatus { get; }
    }
}
