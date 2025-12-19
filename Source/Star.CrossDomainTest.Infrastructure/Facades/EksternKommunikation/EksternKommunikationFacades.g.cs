using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EksternKommunikationFacades : IFacades
    {
        public EksternKommunikationFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Abonnement = new AbonnementFacades(testPerson, securityContext, serviceProvider);
            Besked = new BeskedFacades(testPerson, securityContext, serviceProvider);
            Beskedtype = new BeskedtypeFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            ContactInformationVerification = new ContactInformationVerificationFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            ExternalCommunicationStatus = new ExternalCommunicationStatusFacades(testPerson, securityContext, serviceProvider);
        }

        public AbonnementFacades Abonnement { get; }
        public BeskedFacades Besked { get; }
        public BeskedtypeFacades Beskedtype { get; }
        public CodeListsFacades CodeLists { get; }
        public ContactInformationVerificationFacades ContactInformationVerification { get; }
        public DynamicTextFacades DynamicText { get; }
        public ExternalCommunicationStatusFacades ExternalCommunicationStatus { get; }
    }
}
