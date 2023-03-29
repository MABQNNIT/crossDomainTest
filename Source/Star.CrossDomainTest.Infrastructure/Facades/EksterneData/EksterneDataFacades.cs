using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    public class EksterneDataFacades : IFacades
    {
        public EksterneDataFacades(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {

        }
    }
}