//using Star.AuthAccessEngine.CrossDomainTest;

using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.Framework.Security;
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
        event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
        event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

        Task<TestPerson> Build(IContainerEnvironment containerEnvironment, ISecurityContext securityContext, DateTime expiryDateTime, CancellationToken cancellationToken);
        //ICrossDomainTestPersonBuilder DemoBool(bool mandatoryBool, bool? nullableBool, bool boolWithDefault = true, bool? nullableBoolWithDefault = true);
        //ICrossDomainTestPersonBuilder DemoCodeList(ContactGroupTypeCodeList mandatoryCodeList, ContactGroupTypeCodeList? nullableCodeList, ContactGroupTypeCodeList mandatoryCodeListWithDefaultValue = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, ContactGroupTypeCodeList? nullableCodeListWithDefaultValue = ContactGroupTypeCodeList.Revalidering);
        //ICrossDomainTestPersonBuilder DemoDateTime(DateTime mandatoryDateTime, DateTime? nullableDateTime, DateOnly mandatoryDate, DateOnly? nullableDate);
        //ICrossDomainTestPersonBuilder DemoGuid(Guid mandatoryGuid, Guid? nullableGuid);
        //ICrossDomainTestPersonBuilder DemoString(string mandatoryString, string? nullableString, string mandatoryStringWithDefaultValue = "test", string? nullablemStringWithDefaultValue = "test");
        ICrossDomainTestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action);
        ICrossDomainTestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action);
        ICrossDomainTestPersonBuilder WithAge(int age);
        ICrossDomainTestPersonBuilder WithAge(int minAge, int maxAge);
        ICrossDomainTestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate = null);
        ICrossDomainTestPersonBuilder WithCpr(string cpr);
        ICrossDomainTestPersonBuilder WithDefaultCv();
        ICrossDomainTestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null);
        ICrossDomainTestPersonBuilder WithJobCenter(string jobCenter = "10100");
        ICrossDomainTestPersonBuilder WithJobCenterAccess(string jobCenter);
        ICrossDomainTestPersonBuilder WithMunicipality(string municipality = "101");
        ICrossDomainTestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null, double? latitude = null, double? longitude = null);
        ICrossDomainTestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName);
        ICrossDomainTestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, ContactGroupTypeCodeList? contactGroup = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet", bool deleteMe = true, bool? deleteMe2 = true, Guid? myGuid = null, DateOnly? myDateOnly = null, byte[]? myByteArray = null);
        ICrossDomainTestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus);
        ICrossDomainTestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe");
        ICrossDomainTestPersonBuilder WithUnemploymentFund(string unemploymentFund = "42");
        ICrossDomainTestPersonBuilder WithUnemploymentFund(string unemploymentFund, DateTime startDate, DateTime? endDate = null);
    }
}