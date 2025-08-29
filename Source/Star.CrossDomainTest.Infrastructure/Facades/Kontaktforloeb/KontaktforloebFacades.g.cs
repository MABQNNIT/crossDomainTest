using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KontaktforloebFacades : IFacades
    {
        public KontaktforloebFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            AfholdtSamtale = new AfholdtSamtaleFacades(testPerson, securityContext, serviceProvider);
            BorgerBooking = new BorgerBookingFacades(testPerson, securityContext, serviceProvider);
            BorgerBookingTestSetup = new BorgerBookingTestSetupFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            Frist = new FristFacades(testPerson, securityContext, serviceProvider);
            Indkaldelse = new IndkaldelseFacades(testPerson, securityContext, serviceProvider);
            JobnetBooking = new JobnetBookingFacades(testPerson, securityContext, serviceProvider);
            KontaktforloebStatus = new KontaktforloebStatusFacades(testPerson, securityContext, serviceProvider);
        }

        public AfholdtSamtaleFacades AfholdtSamtale { get; }
        public BorgerBookingFacades BorgerBooking { get; }
        public BorgerBookingTestSetupFacades BorgerBookingTestSetup { get; }
        public CodeListsFacades CodeLists { get; }
        public DynamicTextFacades DynamicText { get; }
        public FristFacades Frist { get; }
        public IndkaldelseFacades Indkaldelse { get; }
        public JobnetBookingFacades JobnetBooking { get; }
        public KontaktforloebStatusFacades KontaktforloebStatus { get; }
    }
}
