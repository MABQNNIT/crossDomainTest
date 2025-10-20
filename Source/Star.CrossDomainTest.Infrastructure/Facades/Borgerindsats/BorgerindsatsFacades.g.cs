using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerindsatsFacades : IFacades
    {
        public BorgerindsatsFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Aktivitet = new AktivitetFacades(testPerson, securityContext, serviceProvider);
            Asylovergivelse = new AsylovergivelseFacades(testPerson, securityContext, serviceProvider);
            BorgerindsatsStatus = new BorgerindsatsStatusFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            Integrationslov = new IntegrationslovFacades(testPerson, securityContext, serviceProvider);
            KravTilJobsoegning = new KravTilJobsoegningFacades(testPerson, securityContext, serviceProvider);
            LetasylIntegrationslov = new LetasylIntegrationslovFacades(testPerson, securityContext, serviceProvider);
            MinPlan = new MinPlanFacades(testPerson, securityContext, serviceProvider);
            Plan = new PlanFacades(testPerson, securityContext, serviceProvider);
            Rehabiliteringsforloeb = new RehabiliteringsforloebFacades(testPerson, securityContext, serviceProvider);
            Rehabiliteringsindstilling = new RehabiliteringsindstillingFacades(testPerson, securityContext, serviceProvider);
            Udb = new UdbFacades(testPerson, securityContext, serviceProvider);
        }

        public AktivitetFacades Aktivitet { get; }
        public AsylovergivelseFacades Asylovergivelse { get; }
        public BorgerindsatsStatusFacades BorgerindsatsStatus { get; }
        public CodeListsFacades CodeLists { get; }
        public DynamicTextFacades DynamicText { get; }
        public IntegrationslovFacades Integrationslov { get; }
        public KravTilJobsoegningFacades KravTilJobsoegning { get; }
        public LetasylIntegrationslovFacades LetasylIntegrationslov { get; }
        public MinPlanFacades MinPlan { get; }
        public PlanFacades Plan { get; }
        public RehabiliteringsforloebFacades Rehabiliteringsforloeb { get; }
        public RehabiliteringsindstillingFacades Rehabiliteringsindstilling { get; }
        public UdbFacades Udb { get; }
    }
}
