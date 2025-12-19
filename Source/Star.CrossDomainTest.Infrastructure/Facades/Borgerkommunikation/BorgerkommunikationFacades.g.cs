using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerkommunikationFacades : IFacades
    {
        public BorgerkommunikationFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            AndenAktoerHenvisning = new AndenAktoerHenvisningFacades(testPerson, securityContext, serviceProvider);
            BorgerFlytte = new BorgerFlytteFacades(testPerson, securityContext, serviceProvider);
            BorgerkommunikationStatus = new BorgerkommunikationStatusFacades(testPerson, securityContext, serviceProvider);
            CitizenDeletionRequest = new CitizenDeletionRequestFacades(testPerson, securityContext, serviceProvider);
            CitizenMessage = new CitizenMessageFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            FagprofessionelKontakt = new FagprofessionelKontaktFacades(testPerson, securityContext, serviceProvider);
            Gaesteadgang = new GaesteadgangFacades(testPerson, securityContext, serviceProvider);
            Jobcentertilknytning = new JobcentertilknytningFacades(testPerson, securityContext, serviceProvider);
            JobnetUserLogon = new JobnetUserLogonFacades(testPerson, securityContext, serviceProvider);
            PersonContactInformation = new PersonContactInformationFacades(testPerson, securityContext, serviceProvider);
            PersonGroupProject = new PersonGroupProjectFacades(testPerson, securityContext, serviceProvider);
            Personkommentar = new PersonkommentarFacades(testPerson, securityContext, serviceProvider);
            PersonNotificationReminder = new PersonNotificationReminderFacades(testPerson, securityContext, serviceProvider);
            TemporaryAddress = new TemporaryAddressFacades(testPerson, securityContext, serviceProvider);
            Tilkendegivelse = new TilkendegivelseFacades(testPerson, securityContext, serviceProvider);
            UnemploymentFundMembership = new UnemploymentFundMembershipFacades(testPerson, securityContext, serviceProvider);
        }

        public AndenAktoerHenvisningFacades AndenAktoerHenvisning { get; }
        public BorgerFlytteFacades BorgerFlytte { get; }
        public BorgerkommunikationStatusFacades BorgerkommunikationStatus { get; }
        public CitizenDeletionRequestFacades CitizenDeletionRequest { get; }
        public CitizenMessageFacades CitizenMessage { get; }
        public CodeListsFacades CodeLists { get; }
        public DynamicTextFacades DynamicText { get; }
        public FagprofessionelKontaktFacades FagprofessionelKontakt { get; }
        public GaesteadgangFacades Gaesteadgang { get; }
        public JobcentertilknytningFacades Jobcentertilknytning { get; }
        public JobnetUserLogonFacades JobnetUserLogon { get; }
        public PersonContactInformationFacades PersonContactInformation { get; }
        public PersonGroupProjectFacades PersonGroupProject { get; }
        public PersonkommentarFacades Personkommentar { get; }
        public PersonNotificationReminderFacades PersonNotificationReminder { get; }
        public TemporaryAddressFacades TemporaryAddress { get; }
        public TilkendegivelseFacades Tilkendegivelse { get; }
        public UnemploymentFundMembershipFacades UnemploymentFundMembership { get; }
    }
}
