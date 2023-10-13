using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullBrokerServicesTestPersonCreator : IBrokerServicesTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
    {
        return Task.CompletedTask;
    }

    public IBrokerServicesTestPersonCreator WithExternalOperatorRun(string cvr, string pNumber, string jobCenterCode, DateTime startDate, DateTime? endDate)
    {
        return this;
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
