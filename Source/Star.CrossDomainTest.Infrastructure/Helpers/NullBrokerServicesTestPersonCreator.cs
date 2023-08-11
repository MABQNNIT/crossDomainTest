using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullBrokerServicesTestPersonCreator : IBrokerServicesTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
    {
        return Task.CompletedTask;
    }

    public IBrokerServicesTestPersonCreator WithJobCenter(string jobCenterCode)
    {
        return this;
    }

    public IBrokerServicesTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate)
    {
        return this;
    }
}
