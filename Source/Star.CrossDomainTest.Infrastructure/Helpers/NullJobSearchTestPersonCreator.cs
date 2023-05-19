using System;
using System.Threading.Tasks;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.JobSearch.Cv.DomainModel.CodeLists.Static;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class NullJobSearchTestPersonCreator : IJobSearchTestPersonCreator
{
    public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;
    public IJobSearchTestPersonCreator WithMunicipality(string municipalityCode) => this;
    public IJobSearchTestPersonCreator WithJobCenter(string jobCenterCode) => this;
    public IJobSearchTestPersonCreator WithUnemploymentFund(int unemploymentFundCode) => this;
    public IJobSearchTestPersonCreator WithUnemploymentFund(string unemploymentFundCode) => this;
    public IJobSearchTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;
    public IJobSearchTestPersonCreator WithContactGroup(ContactGroupTypeCodeList contactGroupId, DateTime? startDate = null, DateTime? endDate = null) => this;
    public IJobSearchTestPersonCreator WithCv(Action<IJobSearchCvCreator> creatorAction, CvStatusTypeCodeList cvStatus = CvStatusTypeCodeList.Pabegyndt,
        CvAvailabilityTypeCodeList cvAvailability = CvAvailabilityTypeCodeList.IkkeTilgaengeligForSoegning, DateTime? createdDateTime = null,
        DateTime? updatedDateTime = null) => this;

    public IJobSearchTestPersonCreator WithCvRequirement(CvRequirementTypeCodeList cvRequirement) => this;

    public IJobSearchTestPersonCreator WithJobTarget(int discoWebIdentifier = 2381257, int? yearLastUsed = null,
        int monthsOfExperience = 10,
        string conceptUriDa = "http://data.europa.eu/esco/occupation/90f75f67-495d-49fa-ab57-2f320e251d7e",
        string preferredLabelDa = "Kok") => this;

    public IJobSearchTestPersonCreator WithPersonAddress(string coName,
        string mailDeliverySublocationIdentifier, string streetName,
        string streetNameAbbreviated, string streetBuildingIdentifier, string floorIdentifier,
        string suiteIdentifier, string districtSubdivisionIdentifier, short? postOfficeBoxIdentifier,
        string postCodeIdentifier, string districtName, short municipalityCode,
        DateTime? protectedStartDate = null, DateTime? protectedEndDate = null) => this;

    public IJobSearchTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

    public IJobSearchTestPersonCreator WithPersonContactData(string personContactData, PersonContactDataTypeCodeList personContactDataTypeIdentifier) => this;

    public IJobSearchTestPersonCreator WithPersonName(string? givenName = "Fornavn", string? middleName = "Mellemnavn", string? surname = "Efternavn") => this;

    public IJobSearchTestPersonCreator WithRehabilitationProcessStatus(
        RehabilitationProcessStatusTypeCodeList rehabilitationProcessStatusTypeIdentifier, DateTime? createdDateTime = null,
        DateTime? updatedDateTime = null) => this;
}