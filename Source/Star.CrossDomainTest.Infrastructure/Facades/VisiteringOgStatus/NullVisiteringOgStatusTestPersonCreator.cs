using Star.Foundation.CrossDomainTestFramework;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.VisiteringOgStatus.DomainModel.CodeLists.Static;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    internal class NullVisiteringOgStatusTestPersonCreator : IVisiteringOgStatusTestPersonCreator
    {
        public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

        public IVisiteringOgStatusTestPersonCreator InContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, Guid? identifier = null, DateTime? endDate = null, DateTime? insertDateTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithAbsence(DateTime startDate, DateTime endDate, Guid identifier, AbsenceTypeCodeList absenceType = AbsenceTypeCodeList.MidlertidigtArbejde) => this;

        public IVisiteringOgStatusTestPersonCreator WithActivitySupplement(DateTime haendelsesdato, DateTime? slutdato = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupType, DateTime? startTime = null, DateTime? endTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithJobCenter(string jobCenterCode) => this;

        public IVisiteringOgStatusTestPersonCreator WithJobCenter(string jobCenterCode, DateTime? insertTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithNotificationEventDocument(Guid documentIdentifier, byte[]? documentData = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithPersonCategory(Star.VisiteringOgStatus.CodeLists.PersonCategoryTypeCodeList personCategory, string correctionComment = null, DateTime? insertDateTime = null) => this;

        public IVisiteringOgStatusTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

        public IVisiteringOgStatusTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;

        public IVisiteringOgStatusTestPersonCreator WithUnemploymentFund(int unemploymentFundCode, DateTime startDate, DateTime? endDate = null) => this;
    }
}
