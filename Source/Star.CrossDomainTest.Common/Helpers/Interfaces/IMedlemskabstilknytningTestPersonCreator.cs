using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.Helpers.Interfaces
{
    public interface IMedlemskabstilknytningTestPersonCreator : ITestPersonCreator
    {
        Task Create(IBuilderInput testPerson, CancellationToken cancellationToken, ISecurityContext? securityContext = null);
        IMedlemskabstilknytningTestPersonCreator WithExternalOperator(string jobCenterCode, DateTime? startDate, DateTime? endDate, string cvr);
        IMedlemskabstilknytningTestPersonCreator WithJobCenter(int jobCenterCode);
        IMedlemskabstilknytningTestPersonCreator WithUnemploymentFund(string code, DateTime startDate, DateTime? endDate);
    }
}