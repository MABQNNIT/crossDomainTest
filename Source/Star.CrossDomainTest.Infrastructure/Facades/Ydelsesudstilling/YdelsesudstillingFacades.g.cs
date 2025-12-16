using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class YdelsesudstillingFacades : IFacades
    {
        public YdelsesudstillingFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            Arbejdsmarkedsbalance = new ArbejdsmarkedsbalanceFacades(testPerson, securityContext, serviceProvider);
            BenefitsAccount = new BenefitsAccountFacades(testPerson, securityContext, serviceProvider);
            Borgerdashboard = new BorgerdashboardFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Dagpenge = new DagpengeFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            EarlyPension = new EarlyPensionFacades(testPerson, securityContext, serviceProvider);
            Efterloensret = new EfterloensretFacades(testPerson, securityContext, serviceProvider);
            Efterloensudbetaling = new EfterloensudbetalingFacades(testPerson, securityContext, serviceProvider);
            EOESDagpenge = new EOESDagpengeFacades(testPerson, securityContext, serviceProvider);
            Feriedagpenge = new FeriedagpengeFacades(testPerson, securityContext, serviceProvider);
            Forsoergelseshistorik = new ForsoergelseshistorikFacades(testPerson, securityContext, serviceProvider);
            Pensionsdata = new PensionsdataFacades(testPerson, securityContext, serviceProvider);
            Virksomhedsdashboard = new VirksomhedsdashboardFacades(testPerson, securityContext, serviceProvider);
        }

        public ArbejdsmarkedsbalanceFacades Arbejdsmarkedsbalance { get; }
        public BenefitsAccountFacades BenefitsAccount { get; }
        public BorgerdashboardFacades Borgerdashboard { get; }
        public CodeListsFacades CodeLists { get; }
        public DagpengeFacades Dagpenge { get; }
        public DynamicTextFacades DynamicText { get; }
        public EarlyPensionFacades EarlyPension { get; }
        public EfterloensretFacades Efterloensret { get; }
        public EfterloensudbetalingFacades Efterloensudbetaling { get; }
        public EOESDagpengeFacades EOESDagpenge { get; }
        public FeriedagpengeFacades Feriedagpenge { get; }
        public ForsoergelseshistorikFacades Forsoergelseshistorik { get; }
        public PensionsdataFacades Pensionsdata { get; }
        public VirksomhedsdashboardFacades Virksomhedsdashboard { get; }
    }
}
