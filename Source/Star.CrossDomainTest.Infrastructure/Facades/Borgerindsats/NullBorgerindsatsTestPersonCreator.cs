using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerindsats.DomainModel.CodeLists.Static;
using Star.Foundation.CrossDomainTestFramework;
using PersonCivilRegistrationStatusTypeCodeList = Star.Borgerindsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats;

internal class NullBorgerindsatsTestPersonCreator : IBorgerindsatsTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

    public IBorgerindsatsTestPersonCreator WithAsylumTransition(DateTime asylumDate, short municipality, string? correctionComment = null, DateTime? earlyDate = null, DateTime? earlyIntegrationDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupTypeId) => this;

    public IBorgerindsatsTestPersonCreator WithJobCenter(string jobCenterCode) => this;

    public IBorgerindsatsTestPersonCreator WithMunicipalityJobCenterRelation(int jobCenterCode, int municipalityCode) => this;

    public IBorgerindsatsTestPersonCreator WithPersonAddress(DateTime? protectedStartDate = null, DateTime? protectedEndDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

    public IBorgerindsatsTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupId, DateTime? startDate = null, DateTime? endDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate = null) => this;

    public IBorgerindsatsTestPersonCreator WithPersonkategori(PersonCategoryTypeCodeList personkategori, DateTime? incidentDate = null, Guid? externalIdentifier = null) => this;

    public IBorgerindsatsTestPersonCreator WithPersonkategori(PersonCategoryTypeCodeList personkategoriTypeId, DateTime incidentDate) => this;

    public IBorgerindsatsTestPersonCreator WithPersonkategori(Star.Borgerindsats.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList personkategori, DateTime? incidentDate = null, Guid? externalIdentifier = null) => this;

    public IBorgerindsatsTestPersonCreator WithPersonkategori(Star.Borgerindsats.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList personkategoriTypeId, DateTime incidentDate) => this;

    public IBorgerindsatsTestPersonCreator WithOccupation(string ConceptUriDa, Guid aliasIdentifier) => this;
}