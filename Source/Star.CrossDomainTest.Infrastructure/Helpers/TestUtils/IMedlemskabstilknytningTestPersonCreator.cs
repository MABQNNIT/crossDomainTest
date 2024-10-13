using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils
{
    internal interface IMedlemskabstilknytningTestPersonCreator : ITestPersonCreator
    {
        Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null);
        IMedlemskabstilknytningTestPersonCreator WithExternalOperator(string jobCenterCode, DateTime? startDate, DateTime? endDate, string cvr);
        IMedlemskabstilknytningTestPersonCreator WithJobCenter(int jobCenterCode);
        IMedlemskabstilknytningTestPersonCreator WithUnemploymentFund(string code, DateTime startDate, DateTime? endDate);
    }
}