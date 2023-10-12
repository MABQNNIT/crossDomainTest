using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.Borgerkommunikation.DomainModel.CodeLists.Static;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation;

internal class NullBorgerkommunikationTestPersonCreator : IBorgerkommunikationTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IBorgerkommunikationTestPersonCreator InUnemploymentFund(int unemploymentFundCode) => this;

    public IBorgerkommunikationTestPersonCreator WithAuthorityDirectMunicipalityJobCenterRelationTestData(int? onlyMunicipalityCode = null) => this;

    public IBorgerkommunikationTestPersonCreator WithAuthorityJobCenter(string jobCenterCode, string jobCenterName) => this;

    public IBorgerkommunikationTestPersonCreator WithBorgerstamdata(PersonCivilRegistrationStatusTypeCodeList status = PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister) => this;

    public IBorgerkommunikationTestPersonCreator WithCompanyCoreDataAndProductionUnit(string cvr, string pUnit) => this;

    public IBorgerkommunikationTestPersonCreator WithContactGroup(int contactGroupTypeId, DateTime startDate, DateTime? endDate = null) => this;

    public IBorgerkommunikationTestPersonCreator WithContactGroup(KontaktgruppeTypeCodeList kontaktgruppeTypeId, DateTime? starttidspunkt = null, DateTime? sluttidspunkt = null) => this;

    public IBorgerkommunikationTestPersonCreator WithExternalOperatorRun(string cvr, string impersonatedOrganisationCode, DateTime startDate, DateTime? endDate = null) => this;

    public IBorgerkommunikationTestPersonCreator WithExternalOperatorRun(Guid externalOperatorIdentifier, string cvr, string impersonatedOrganisationCode, DateTime startDate, DateTime? endDate = null, string pNumber = "0123456789") => this;

    public IBorgerkommunikationTestPersonCreator WithFagprofessionelKontakt(FagprofessionelKontaktRolleTypeCodeList roleType, OrganisationTypeCodeList organisationType, string organisationCode, DateTime startDate, DateTime? endDate = null, Guid? identifier = null) => this;

    public IBorgerkommunikationTestPersonCreator WithJobCenter(string jobCenterCode) => this;

    public IBorgerkommunikationTestPersonCreator WithJobCenterAndAuthorityRelation(string jobCenterCode) => this;

    public IBorgerkommunikationTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

    public IBorgerkommunikationTestPersonCreator WithPersonComment(string comment, Guid? identifier, DateTime? createdDateTime) => this;
}