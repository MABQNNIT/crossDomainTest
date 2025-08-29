using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonNotificationReminderFacades
    {
        public PersonNotificationReminderFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            V1 = new PersonNotificationReminderV1Facade(testPerson, securityContext, serviceProvider);
        }

        public PersonNotificationReminderV1Facade V1 { get; }
    }
}
