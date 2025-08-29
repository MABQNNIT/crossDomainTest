using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KompositFacades : IFacades
    {
        public KompositFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            Enrollment = new EnrollmentFacades(testPerson, securityContext, serviceProvider);
            IllnessRegistration = new IllnessRegistrationFacades(testPerson, securityContext, serviceProvider);
            MinPlan = new MinPlanFacades(testPerson, securityContext, serviceProvider);
            Ungeindsats = new UngeindsatsFacades(testPerson, securityContext, serviceProvider);
            UsernamePassword = new UsernamePasswordFacades(testPerson, securityContext, serviceProvider);
            Virksomhedsordning = new VirksomhedsordningFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public EnrollmentFacades Enrollment { get; }
        public IllnessRegistrationFacades IllnessRegistration { get; }
        public MinPlanFacades MinPlan { get; }
        public UngeindsatsFacades Ungeindsats { get; }
        public UsernamePasswordFacades UsernamePassword { get; }
        public VirksomhedsordningFacades Virksomhedsordning { get; }
    }
}
