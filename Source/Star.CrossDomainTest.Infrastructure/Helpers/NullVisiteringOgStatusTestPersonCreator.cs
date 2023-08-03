using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.VisiteringOgStatus.DomainModel.CodeLists.Static;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    internal class NullVisiteringOgStatusTestPersonCreator : IVisiteringOgStatusTestPersonCreator
    {
        public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

        public IVisiteringOgStatusTestPersonCreator InContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, Guid? identifier = null, DateTime? endDate = null, DateTime? insertDateTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithActivitySupplement(DateTime haendelsesdato, DateTime? slutdato = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupType, DateTime? startTime = null, DateTime? endTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithJobCenter(string jobCenterCode) => this;

        public IVisiteringOgStatusTestPersonCreator WithPersonCategory(CategoryTypeCodeList personCategory, string correctionComment = null, DateTime? insertDateTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

        public IVisiteringOgStatusTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;

        public IVisiteringOgStatusTestPersonCreator WithUnemploymentFund(int unemploymentFundCode, DateTime startDate, DateTime? endDate = null) => this;
    }
}
