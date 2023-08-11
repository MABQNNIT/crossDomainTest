using Star.Foundation.CrossDomainTestFramework;
using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal interface IBrokerServicesTestPersonCreator : ITestPersonCreator
    {
        IBrokerServicesTestPersonCreator WithJobCenter(string jobCenterCode);
        IBrokerServicesTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate);
    }
}