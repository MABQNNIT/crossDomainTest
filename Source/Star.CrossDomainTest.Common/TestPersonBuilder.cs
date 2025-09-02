//using Star.AuthAccessEngine.CrossDomainTest;

using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Cpr;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.ComponentModel;
using TestPerson = Star.CrossDomainTest.Common.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.Common;

public class TestPersonBuilder : ITestPersonBuilder
{
    public static readonly DataCatalog DataCatalog = new();
    private string? _jobCenterCode = null;
    private string? _unemploymentFundCode = null;
    private string? _cpr = null;
    private int? _minAge = null;
    private int? _maxAge = null;
    private readonly List<Action<IJobSearchTestPersonCreator?>> _jobSearchTestPersonCreatorActions = new();
    private readonly List<Action<IEksternKommunikationTestPersonCreator?>> _eksternKommunikationTestPersonCreatorActions = new();
    private readonly List<Action<IEksterneDataTestPersonCreator?>> _eksterneDataTestPersonCreatorActions = new();
    private readonly List<Action<IBorgerkommunikationTestPersonCreator?>> _borgerKommunikationTestPersonCreatorActions = new();
    private readonly List<Action<IVisiteringOgStatusTestPersonCreator?>> _visiteringOgStatusTestPersonCreatorActions = new();
    private readonly List<Action<IKontaktforloebTestPersonCreator?>> _kontaktforloebTestPersonCreatorActions = new();
    private readonly List<Action<IBorgerindsatsTestPersonCreator?>> _borgerindsatsTestPersonCreatorActions = new();
    private readonly List<Action<IVirksomhedsIndsatsTestPersonCreator?>> _virksomhedsIndsatsTestPersonCreatorActions = new();
    private readonly List<Action<IMatchTestPersonCreator?>> _matchTestPersonCreatorActions = new();
    private readonly List<Action<IYdelsesudstillingTestPersonCreator?>> _ydelsesudstillingTestPersonCreatorActions = new();
    //private readonly List<Action<ITestIdentityCreator?>> _testIdentityCreatorActions = new();
    private readonly List<Action<IMedlemskabstilknytningTestPersonCreator?>> _medlemskabstilknytningTestPersonCreatorActions = new();

    private TestPersonBuilder()
    {
    }

    public static ITestPersonBuilder Create()
    {
        return new TestPersonBuilder();
    }

    public static ITestPersonBuilder CreateFromCpr(string cpr)
    {
        return new TestPersonBuilder().WithCpr(cpr);
    }


    //This factory is only made to improve readability in the test.
    public static ITestPersonBuilder NoTestPerson()
    {
        return Create();
    }

    [Description("Cpr")]
    public ITestPersonBuilder WithCpr(string cpr)
    {
        _cpr = cpr;
        return this;
    }

    [Description("Alder")]
    public ITestPersonBuilder WithAge(int age)
    {
        return WithAge(age, age);
    }

    [Description("Alder")]
    public ITestPersonBuilder WithAge(int minAge, int maxAge)
    {
        _minAge = minAge;
        _maxAge = maxAge;
        return this;
    }

    [Description("Kommunetilknytning")]
    public ITestPersonBuilder WithMunicipality(string municipality = "101")
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));

        return this;
    }

    [Description("Person statuskode")]
    public ITestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));
        _matchTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType(personCivilRegistrationStatus));

        return this;
    }

    [Description("I JobSearch")]
    public ITestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action)
    {
        _jobSearchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksternKommunikation")]
    public ITestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action)
    {
        _eksternKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksterneData")]
    public ITestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action)
    {
        _eksterneDataTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerkommunikation")]
    public ITestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action)
    {
        _borgerKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I VisiteringOgStatus")]
    public ITestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action)
    {
        _visiteringOgStatusTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Kontaktforloeb")]
    public ITestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action)
    {
        _kontaktforloebTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerindsats")]
    public ITestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action)
    {
        _borgerindsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Virksomhedsindsats")]
    public ITestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action)
    {
        _virksomhedsIndsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Match")]
    public ITestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action)
    {
        _matchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Ydelsesudstilling")]
    public ITestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action)
    {
        _ydelsesudstillingTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    //[Description("I AuthAccessEngine")]
    //public ITestPersonBuilder InAuthAccessEngine(Action<ITestIdentityCreator> action)
    //{
    //    _testIdentityCreatorActions.Add(x => { if (x is not null) { action(x); } });
    //    return this;
    //}

    [Description("Anden aktør-henvisning")]
    public ITestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime startDateToInsert = startDate ?? DateTime.Today.AddMonths(-1);
        DateTime endDateToInsert = endDate ?? DateTime.Today.AddDays(1);
        InBorgerkommunikation(creator => creator?.WithExternalOperatorRun(cvr, jobCenterCode, startDateToInsert, endDateToInsert));
        _medlemskabstilknytningTestPersonCreatorActions.Add(creator => creator?.WithExternalOperator(jobCenterCode, startDate, endDate, cvr));

        return this;
    }

    [Description("Jobcenter")]
    public ITestPersonBuilder WithJobCenter(string jobCenter = "10100")
    {
        _jobCenterCode = jobCenter;
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _eksterneDataTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(int.Parse(jobCenter)));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _medlemskabstilknytningTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(int.Parse(jobCenter)));
        return this;
    }

    [Description("Jobcenteradgang")]
    public ITestPersonBuilder WithJobCenterAccess(string jobCenter)
    {
        throw new NotImplementedException();
        //var subjectSerialNumberJobCenter = TestExecutor.ExtractGuid(Constants.JobCenterClientCert.SubjectName);
        //InAuthAccessEngine(x => x
        //    .WithSystem2SystemUser(true)
        //    .WithIdentityKey(subjectSerialNumberJobCenter)
        //    .WithDisplayName("System to System Test Identity")
        //    .AsActiveIdentity()
        //    .WithLastLogon(DateTime.Today.AddMinutes(-30))
        //    .WithAccessAsJobcenter(jobCenter));
        //return this;
    }

    [Description("A-kasse")]
    public ITestPersonBuilder WithUnemploymentFund(string unemploymentFund = "42")
    {
        return WithUnemploymentFund(unemploymentFund, DateTime.Today.AddDays(-1), null);
    }

    [Description("A-kasse")]
    public ITestPersonBuilder WithUnemploymentFund(string unemploymentFund, DateTime startDate, DateTime? endDate = null)
    {
        _unemploymentFundCode = unemploymentFund;

        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(int.Parse(unemploymentFund), startDate, endDate));
        //_borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.InUnemploymentFund(int.Parse(unemploymentFund)));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _medlemskabstilknytningTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));

        return this;
    }

    [Description("CV")]
    public ITestPersonBuilder WithDefaultCv()
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithCv(cv => cv.WithEverydayLifeInfo().WithJobTarget()));
        return this;
    }

    [Description("Borgerens navn")]
    public ITestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe")
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonName(givenName, middleName, surname));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithMasterData(null, null, givenName, middleName, surname));
        return this;
    }

    [Description("Adresse")]
    public ITestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null, double? latitude = null, double? longitude = null)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonAddress(coName, mailDeliverySublocationIdentifier, streetName, streetNameAbbreviated, streetBuildingIdentifier, floorIdentifier, suiteIdentifier, districtSubdivisionIdentifier, postOfficeBoxIdentifier, postCodeIdentifier, districtName, municipalityCode, latitude, longitude, protectedStartDate, protectedEndDate));
        return this;
    }

    [Description("Adresse")]
    public ITestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonAddress(streetName: streetName, streetBuildingIdentifier: streetBuildingIdentifier, postCodeIdentifier: postCodeIdentifier, districtName: districtName));
        return this;
    }

    [Description("Kontaktgruppe")]
    public ITestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate = null)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithKontaktgruppe(contactGroup, startDate, endDate));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.InContactGroup(contactGroup, startDate, endDate));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));

        return this;
    }

    public ITestPersonBuilder DemoCodeList(ContactGroupTypeCodeList mandatoryCodeList, ContactGroupTypeCodeList? nullableCodeList, ContactGroupTypeCodeList mandatoryCodeListWithDefaultValue = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, ContactGroupTypeCodeList? nullableCodeListWithDefaultValue = ContactGroupTypeCodeList.Revalidering)
    {
        return this;
    }


    public ITestPersonBuilder DemoGuid(Guid mandatoryGuid, Guid? nullableGuid)
    {
        return this;
    }

    public ITestPersonBuilder DemoBool(bool mandatoryBool, bool? nullableBool, bool boolWithDefault = true, bool? nullableBoolWithDefault = true)
    {
        return this;
    }

    public ITestPersonBuilder DemoDateTime(DateTime mandatoryDateTime, DateTime? nullableDateTime, DateOnly mandatoryDate, DateOnly? nullableDate)
    {
        return this;
    }


    public ITestPersonBuilder DemoString(string mandatoryString, string? nullableString, string mandatoryStringWithDefaultValue = "test", string? nullablemStringWithDefaultValue = "test")
    {
        return this;
    }

    [Description("Personkategori")]
    public ITestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, ContactGroupTypeCodeList? contactGroup = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet", bool deleteMe = true, bool? deleteMe2 = true, Guid? myGuid = null, DateOnly? myDateOnly = null, byte[]? myByteArray = null)
    {
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori(personCategory, incidentDate, externalIdentifier));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori(personCategory, incidentDate, externalIdentifier));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithPersonCategory(personCategory, correctionComment, incidentDate));
        return this;
    }

    //[Description("System2System Identity")]
    //public ITestPersonBuilder WithSystem2SystemIdentity(string subjectserialnumber = null)
    //{
    //    _testIdentityCreatorActions.Add(creator => creator?
    //        .WithSystem2SystemUser(true)
    //        .WithIdentityKey(subjectserialnumber ?? Guid.NewGuid().ToString("D"))
    //        .WithDisplayName("System to System Test Identity")
    //        .AsActiveIdentity()
    //        .WithLastLogon(DateTime.Today.AddMinutes(-30)));

    //    return this;
    //}

    public async Task<TestPerson> Build(IContainerEnvironment containerEnvironment, CancellationToken cancellationToken)
    {
        //_eksterneDataTestPersonCreatorActions.Add((IEksterneDataTestPersonCreator? creator) =>
        //{
        //    new EksterneDataStaticTestDataCreatorFactory().Create(containerEnvironment.EksterneData.Database.GetConnectionString()).Create(GetSecurityContext());
        //});
        //_borgerKommunikationTestPersonCreatorActions.Add((creator) =>
        //{
        //    new BorgerkommunikationStaticTestDataCreatorFactory().Create(containerEnvironment.Borgerkommunikation.Database.GetConnectionString()).Create(GetSecurityContext());
        //});
        //_borgerindsatsTestPersonCreatorActions.Add((creator) =>
        //{
        //    new BorgerindsatsStaticTestDataCreatorFactory().Create(containerEnvironment.Borgerindsats.Database.GetConnectionString()).Create(GetSecurityContext());
        //});


        //ICprGenerator cprGenerator = new FakeCprGenerator();
        ICprGenerator cprGenerator = new RandomCprGenerator();
        string cpr = _cpr ?? cprGenerator.Generate(_minAge ?? 15, _maxAge ?? 150, _ => false);



        ISecurityContext securityContext = GetSecurityContext();

        //initialize all test person creators. If eg. the ''JobSearch domain is not initialized during this test the 'IJobSearchTestPersonCreator' will be null and will ignored during data creation
        IJobSearchTestPersonCreator? jobSearchTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasJobSearch ? null : new JobSearchTestPersonCreatorFactory().Create(containerEnvironment.JobSearch.Database.GetConnectionString(true));
        IEksternKommunikationTestPersonCreator? eksternKommunikationTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasEksternKommunikation ? null : new EksternKommunikationTestPersonCreatorFactory().Create(containerEnvironment.EksternKommunikation.Database.GetConnectionString(true));
        IEksterneDataTestPersonCreator? eksterneDataTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasEksterneData ? null : new EksterneDataTestPersonCreatorFactory().Create(containerEnvironment.EksterneData.Database.GetConnectionString(true));
        IBorgerkommunikationTestPersonCreator? borgerKommunikationTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasBorgerkommunikation ? null : new BorgerkommunikationTestPersonCreatorFactory().Create(containerEnvironment.Borgerkommunikation.Database.GetConnectionString(true));
        IVisiteringOgStatusTestPersonCreator? visiteringOgStatusTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasVisiteringOgStatus ? null : new VisiteringOgStatusTestPersonCreatorFactory().Create(containerEnvironment.VisiteringOgStatus.Database.GetConnectionString(true));
        IKontaktforloebTestPersonCreator? kontaktforloebTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasKontaktforloeb ? null : new KontaktforloebTestPersonCreatorFactory().Create(containerEnvironment.Kontaktforloeb.Database.GetConnectionString(true));
        IBorgerindsatsTestPersonCreator? borgerindsatsTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasBorgerindsats ? null : new BorgerindsatsTestPersonCreatorFactory().Create(containerEnvironment.Borgerindsats.Database.GetConnectionString(true));
        IVirksomhedsIndsatsTestPersonCreator? virksomhedsIndsatsTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasVirksomhedsIndsats ? null : new VirksomhedsIndsatsTestPersonCreatorFactory().Create(containerEnvironment.VirksomhedsIndsats.Database.GetConnectionString(true));
        IMatchTestPersonCreator? matchTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasMatch ? null : new MatchTestPersonCreatorFactory().Create(containerEnvironment.Match.Database.GetConnectionString(true));
        IYdelsesudstillingTestPersonCreator? ydelsesudstillingTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasYdelsesudstilling ? null : new YdelsesudstillingTestPersonCreatorFactory().Create(containerEnvironment.Ydelsesudstilling.Database.GetConnectionString(true));
        //ITestIdentityCreator? testIdentityCreator = !containerEnvironment.ActiveEnvironments.HasAuthAccessEngine ? null : new TestIdentityCreatorFactory().Create(containerEnvironment.AuthAccessEngine.Database.GetConnectionString(true));
        IMedlemskabstilknytningTestPersonCreator? medlemskabstilknytningTestPersonCreator = !containerEnvironment.ActiveEnvironments.HasMedlemskabstilknytning ? null : new MedlemskabstilknytningTestPersonCreator(containerEnvironment.Medlemskabstilknytning.Database.GetConnectionString(true));

        await ValidatePersonDoesNotAlreadyExist(cpr, [jobSearchTestPersonCreator, eksternKommunikationTestPersonCreator, eksterneDataTestPersonCreator, borgerKommunikationTestPersonCreator, visiteringOgStatusTestPersonCreator, kontaktforloebTestPersonCreator, borgerindsatsTestPersonCreator, virksomhedsIndsatsTestPersonCreator, matchTestPersonCreator, ydelsesudstillingTestPersonCreator, medlemskabstilknytningTestPersonCreator]);

        Task? CreateTask<T>(T? creator, List<Action<T?>> actions)
            where T : ITestPersonCreator
        {
            actions.ForEach(action => action(creator));
            return creator?.Create(new BuilderInput(cpr), cancellationToken, securityContext);
        }

        Task?[] tasks =
        {
            CreateTask(jobSearchTestPersonCreator, _jobSearchTestPersonCreatorActions),
            CreateTask(eksternKommunikationTestPersonCreator, _eksternKommunikationTestPersonCreatorActions),
            CreateTask(eksterneDataTestPersonCreator, _eksterneDataTestPersonCreatorActions),
            CreateTask(borgerKommunikationTestPersonCreator, _borgerKommunikationTestPersonCreatorActions),
            CreateTask(visiteringOgStatusTestPersonCreator, _visiteringOgStatusTestPersonCreatorActions),
            CreateTask(kontaktforloebTestPersonCreator, _kontaktforloebTestPersonCreatorActions),
            CreateTask(borgerindsatsTestPersonCreator, _borgerindsatsTestPersonCreatorActions),
            CreateTask(virksomhedsIndsatsTestPersonCreator, _virksomhedsIndsatsTestPersonCreatorActions),
            CreateTask(matchTestPersonCreator, _matchTestPersonCreatorActions),
            CreateTask(ydelsesudstillingTestPersonCreator, _ydelsesudstillingTestPersonCreatorActions),
            CreateTask(medlemskabstilknytningTestPersonCreator, _medlemskabstilknytningTestPersonCreatorActions),
            //CreateTask(testIdentityCreator, _testIdentityCreatorActions)
        };

        foreach (Task t in tasks.Where(x => x != null))
        {
            await t!;
        }

        //await Task.WhenAll(tasks.Where(x => x is not null).Select(x => x!));
        return new TestPerson(cpr, _jobCenterCode, _unemploymentFundCode);
    }

    private static async Task ValidatePersonDoesNotAlreadyExist(string cpr, IEnumerable<ITestPersonCreator?> creators)
    {
        Parallel.ForEach(creators.Where(c => c is not null), creator =>
        {
            bool personAlreadyExists = creator!.PersonExists(cpr).GetAwaiter().GetResult();
            if (personAlreadyExists)
            {
                throw new InvalidOperationException($"Person with cpr {cpr} already exists in {creator.GetType().Name}. Cannot create test person.");
            }
        });
    }

    private static ISecurityContext GetSecurityContext()
    {
        return new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("CrossDomainTest", "CrossDomainTest", null, RequestUserTypeCodeList.Caseworker)
            .Build();
    }
}
