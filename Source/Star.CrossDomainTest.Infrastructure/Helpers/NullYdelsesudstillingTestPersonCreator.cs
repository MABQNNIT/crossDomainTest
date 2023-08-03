using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.CrossDomainTest;
using Star.Ydelsesudstilling.DomainModel.CodeLists.Static;
using System;
using System.Threading.Tasks;
using ContactGroupTypeCodeList = Star.Ydelsesudstilling.DomainModel.CodeLists.Static.ContactGroupTypeCodeList;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

internal class NullYdelsesudstillingTestPersonCreator : IYdelsesudstillingTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IYdelsesudstillingTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupTypeId, DateTime startDate, DateTime? endDate = null) => this;

    public IYdelsesudstillingTestPersonCreator WithIndberetning(PensionsdatatypeCodeList pensiondataType, short aar, short maaned, decimal grad) => this;

    public IYdelsesudstillingTestPersonCreator WithJobCenter(int jobCenterCode) => this;

    public IYdelsesudstillingTestPersonCreator WithUnemploymentFund(int unemploymentFundCode) => this;

    public IYdelsesudstillingTestPersonCreator WithUnemploymentFund(int unemploymentFundCode, DateTime startDate, DateTime? endDate = null) => this;
}