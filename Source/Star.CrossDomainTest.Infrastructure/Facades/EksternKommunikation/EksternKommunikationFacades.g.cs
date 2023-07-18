using Star.CrossDomainTest.Infrastructure.Helpers;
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
            Genafsendelse = new GenafsendelseFacades(testPerson, securityContext, serviceProvider);
            Message = new MessageFacades(testPerson, securityContext, serviceProvider);
            Webhook = new WebhookFacades(testPerson, securityContext, serviceProvider);
        }

        public AbonnementFacades Abonnement { get; }
        public BeskedFacades Besked { get; }
        public BeskedtypeFacades Beskedtype { get; }
        public CodeListsFacades CodeLists { get; }
        public GenafsendelseFacades Genafsendelse { get; }
        public MessageFacades Message { get; }
        public WebhookFacades Webhook { get; }
    }
}
