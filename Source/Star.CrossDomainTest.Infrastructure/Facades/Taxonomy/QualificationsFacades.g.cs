using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class QualificationsFacades
    {
        public QualificationsFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new QualificationsV1Facade(testPerson, securityContext, serviceProvider);
        }

        public QualificationsV1Facade V1 { get; }
    }
}
