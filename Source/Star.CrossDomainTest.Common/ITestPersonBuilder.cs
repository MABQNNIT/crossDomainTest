//using Star.AuthAccessEngine.CrossDomainTest;

using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.CancellationTokenHandling;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using TestPerson = Star.CrossDomainTest.Common.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.Common
{
    public interface ICrossDomainTestPersonBuilder
    {
        Task<TestPerson> Build(IContainerEnvironment containerEnvironment, CancellationToken cancellationToken);
        //ITestPersonBuilder DemoBool(bool mandatoryBool, bool? nullableBool, bool boolWithDefault = true, bool? nullableBoolWithDefault = true);
        //ITestPersonBuilder DemoCodeList(ContactGroupTypeCodeList mandatoryCodeList, ContactGroupTypeCodeList? nullableCodeList, ContactGroupTypeCodeList mandatoryCodeListWithDefaultValue = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, ContactGroupTypeCodeList? nullableCodeListWithDefaultValue = ContactGroupTypeCodeList.Revalidering);
        //ITestPersonBuilder DemoDateTime(DateTime mandatoryDateTime, DateTime? nullableDateTime, DateOnly mandatoryDate, DateOnly? nullableDate);
        //ITestPersonBuilder DemoGuid(Guid mandatoryGuid, Guid? nullableGuid);
        //ITestPersonBuilder DemoString(string mandatoryString, string? nullableString, string mandatoryStringWithDefaultValue = "test", string? nullablemStringWithDefaultValue = "test");
        ITestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action);
        ITestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action);
        ITestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action);
        ITestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action);
        ITestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action);
        ITestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action);
        ITestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action);
        ITestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action);
        ITestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action);
        ITestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action);
        ITestPersonBuilder WithAge(int age);
        ITestPersonBuilder WithAge(int minAge, int maxAge);
        ITestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate = null);
        ITestPersonBuilder WithCpr(string cpr);
        ITestPersonBuilder WithDefaultCv();
        ITestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null);
        ITestPersonBuilder WithJobCenter(string jobCenter = "10100");
        ITestPersonBuilder WithJobCenterAccess(string jobCenter);
        ITestPersonBuilder WithMunicipality(string municipality = "101");
        ITestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null, double? latitude = null, double? longitude = null);
        ITestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName);
        ITestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, ContactGroupTypeCodeList? contactGroup = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet", bool deleteMe = true, bool? deleteMe2 = true, Guid? myGuid = null, DateOnly? myDateOnly = null, byte[]? myByteArray = null);
        ITestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus);
        ITestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe");
        ITestPersonBuilder WithUnemploymentFund(string unemploymentFund = "42");
        ITestPersonBuilder WithUnemploymentFund(string unemploymentFund, DateTime startDate, DateTime? endDate = null);
    }
}