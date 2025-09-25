using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.Common.DataAccess;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Cpr;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.CrossDomainTest.Common.PersonaProviderLogic;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using TestPerson = Star.CrossDomainTest.Common.Helpers.TestUtils.TestPerson;

namespace Star.CrossDomainTest.Common;

public class CrossDomainTestPersonBuilder : ICrossDomainTestPersonBuilder
{
    private PersonName _personName = new PersonName { GivenName = "John", Surname = "Doe" };
    private PersonAddress _personAddress = new PersonAddress
    {
        CoName = "C/O",
        MailDeliverySublocationIdentifier = "Rundetårn",
        StreetName = "Købmagergade",
        StreetNameAbbreviated = "Gågade",
        StreetBuildingIdentifier = "52A",
        FloorIdentifier = "ST",
        SuiteIdentifier = "th",
        DistrictSubdivisionIdentifier = "Hovedstaden",
        PostOfficeBoxIdentifier = 9999,
        PostCodeIdentifier = "1150",
        DistrictName = "København K",
        MunicipalityCode = 101,
        ProtectedStartDate = null,
        ProtectedEndDate = null,
        Latitude = null,
        Longitude = null
    };

    public event EventHandler<TestPersonCreatorStartedEventArgs>? TestPersonCreatorStarted;
    public event EventHandler<TestPersonCreatorCompletedEventArgs>? TestPersonCreatorCompleted;

    protected virtual void OnTestPersonCreatorStarted(StarApplication application, string cpr) => TestPersonCreatorStarted?.Invoke(this, new TestPersonCreatorStartedEventArgs(application, cpr));
    protected virtual void OnTestPersonCreatorCompleted(StarApplication application, string cpr, TimeSpan duration) => TestPersonCreatorCompleted?.Invoke(this, new TestPersonCreatorCompletedEventArgs(application, cpr, duration));



    public static readonly DataCatalog DataCatalog = new();
    private string? _jobCenterCode = null;
    private string? _unemploymentFundCode = null;
    private string? _cpr = null;
    private int? _minAge = null;
    private int? _maxAge = null;
    private string _municipalityCode = "101";
    private PersonCivilRegistrationStatusTypeCodeList _personCivilRegistrationStatus = PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister;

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

    private CrossDomainTestPersonBuilder()
    {
    }

    private readonly List<MethodInvocation> _invocations = new();

    public static ICrossDomainTestPersonBuilder Create()
    {
        CrossDomainTestPersonBuilder implementation = new CrossDomainTestPersonBuilder();
        ICrossDomainTestPersonBuilder recorder = InvocationRecorder.Create<ICrossDomainTestPersonBuilder>(implementation, implementation._invocations);
        return recorder;
    }

    //This factory is only made to improve readability in the test.
    public static ICrossDomainTestPersonBuilder NoTestPerson()
    {
        return Create();
    }

    [Description("Cpr")]
    public ICrossDomainTestPersonBuilder WithCpr(string cpr)
    {
        _cpr = cpr;
        return this;
    }

    [Description("Alder")]
    public ICrossDomainTestPersonBuilder WithAge(int age)
    {
        return WithAge(age, age);
    }

    [Description("Alder")]
    public ICrossDomainTestPersonBuilder WithAge(int minAge, int maxAge)
    {
        _minAge = minAge;
        _maxAge = maxAge;
        return this;
    }

    [Description("Kommunetilknytning")]
    public ICrossDomainTestPersonBuilder WithMunicipality(string municipality = "101")
    {
        _municipalityCode = municipality;

        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));

        return this;
    }

    [Description("Person statuskode")]
    public ICrossDomainTestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus)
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
    public ICrossDomainTestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action)
    {
        _jobSearchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksternKommunikation")]
    public ICrossDomainTestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action)
    {
        _eksternKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksterneData")]
    public ICrossDomainTestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action)
    {
        _eksterneDataTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerkommunikation")]
    public ICrossDomainTestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action)
    {
        _borgerKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I VisiteringOgStatus")]
    public ICrossDomainTestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action)
    {
        _visiteringOgStatusTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Kontaktforloeb")]
    public ICrossDomainTestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action)
    {
        _kontaktforloebTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerindsats")]
    public ICrossDomainTestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action)
    {
        _borgerindsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Virksomhedsindsats")]
    public ICrossDomainTestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action)
    {
        _virksomhedsIndsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Match")]
    public ICrossDomainTestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action)
    {
        _matchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Ydelsesudstilling")]
    public ICrossDomainTestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action)
    {
        _ydelsesudstillingTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    //[Description("I AuthAccessEngine")]
    //public ICrossDomainTestPersonBuilder InAuthAccessEngine(Action<ITestIdentityCreator> action)
    //{
    //    _testIdentityCreatorActions.Add(x => { if (x is not null) { action(x); } });
    //    return this;
    //}

    [Description("Anden aktør-henvisning")]
    public ICrossDomainTestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime startDateToInsert = startDate ?? DateTime.Today.AddMonths(-1);
        DateTime endDateToInsert = endDate ?? DateTime.Today.AddDays(1);
        InBorgerkommunikation(creator => creator?.WithExternalOperatorRun(cvr, jobCenterCode, startDateToInsert, endDateToInsert));
        _medlemskabstilknytningTestPersonCreatorActions.Add(creator => creator?.WithExternalOperator(jobCenterCode, startDate, endDate, cvr));

        return this;
    }

    [Description("Jobcenter")]
    public ICrossDomainTestPersonBuilder WithJobCenter(string jobCenter = "10100")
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
    public ICrossDomainTestPersonBuilder WithJobCenterAccess(string jobCenter)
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
    public ICrossDomainTestPersonBuilder WithUnemploymentFund(string unemploymentFund = "42")
    {
        return WithUnemploymentFund(unemploymentFund, DateTime.Today.AddDays(-1), null);
    }

    [Description("A-kasse")]
    public ICrossDomainTestPersonBuilder WithUnemploymentFund(string unemploymentFund, DateTime startDate, DateTime? endDate = null)
    {
        _unemploymentFundCode = unemploymentFund;

        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(int.Parse(unemploymentFund), startDate, endDate));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _medlemskabstilknytningTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));

        return this;
    }

    [Description("CV")]
    public ICrossDomainTestPersonBuilder WithDefaultCv()
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithCv(cv => cv.WithEverydayLifeInfo().WithJobTarget()));
        return this;
    }

    [Description("Borgerens navn")]
    public ICrossDomainTestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe")
    {
        _personName = new PersonName
        {
            GivenName = givenName,
            MiddleName = middleName,
            Surname = surname
        };

        return this;
    }

    [Description("Adresse")]
    public ICrossDomainTestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null, double? latitude = null, double? longitude = null)
    {
        _personAddress = new PersonAddress
        {
            CoName = coName,
            MailDeliverySublocationIdentifier = mailDeliverySublocationIdentifier,
            StreetName = streetName,
            StreetNameAbbreviated = streetNameAbbreviated,
            StreetBuildingIdentifier = streetBuildingIdentifier,
            FloorIdentifier = floorIdentifier,
            SuiteIdentifier = suiteIdentifier,
            DistrictSubdivisionIdentifier = districtSubdivisionIdentifier,
            PostOfficeBoxIdentifier = postOfficeBoxIdentifier,
            PostCodeIdentifier = postCodeIdentifier,
            DistrictName = districtName,
            MunicipalityCode = municipalityCode,
            ProtectedStartDate = protectedStartDate,
            ProtectedEndDate = protectedEndDate,
            Latitude = latitude,
            Longitude = longitude
        };

        //_jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonAddress(coName, mailDeliverySublocationIdentifier, streetName, streetNameAbbreviated, streetBuildingIdentifier, floorIdentifier, suiteIdentifier, districtSubdivisionIdentifier, postOfficeBoxIdentifier, postCodeIdentifier, districtName, municipalityCode, latitude, longitude, protectedStartDate, protectedEndDate));
        //_borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithMigrationAddress(streetName, streetBuildingIdentifier, int.Parse(postCodeIdentifier), districtName, floorIdentifier, suiteIdentifier, false, coName, null, null, null, null, null, null, null, null));
        return this;
    }

    [Description("Adresse")]
    public ICrossDomainTestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
    {
        return WithPersonAddress(streetName: streetName, streetBuildingIdentifier: streetBuildingIdentifier, postCodeIdentifier: postCodeIdentifier, districtName: districtName, municipalityCode: short.Parse(_municipalityCode));
    }

    [Description("Kontaktgruppe")]
    public ICrossDomainTestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate = null)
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

    public ICrossDomainTestPersonBuilder DemoCodeList(ContactGroupTypeCodeList mandatoryCodeList, ContactGroupTypeCodeList? nullableCodeList, ContactGroupTypeCodeList mandatoryCodeListWithDefaultValue = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, ContactGroupTypeCodeList? nullableCodeListWithDefaultValue = ContactGroupTypeCodeList.Revalidering)
    {
        return this;
    }


    public ICrossDomainTestPersonBuilder DemoGuid(Guid mandatoryGuid, Guid? nullableGuid)
    {
        return this;
    }

    public ICrossDomainTestPersonBuilder DemoBool(bool mandatoryBool, bool? nullableBool, bool boolWithDefault = true, bool? nullableBoolWithDefault = true)
    {
        return this;
    }

    public ICrossDomainTestPersonBuilder DemoDateTime(DateTime mandatoryDateTime, DateTime? nullableDateTime, DateOnly mandatoryDate, DateOnly? nullableDate)
    {
        return this;
    }
    public ICrossDomainTestPersonBuilder DemoString(string mandatoryString, string? nullableString, string mandatoryStringWithDefaultValue = "test", string? nullablemStringWithDefaultValue = "test")
    {
        return this;
    }

    [Description("Personkategori")]
    public ICrossDomainTestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, ContactGroupTypeCodeList? contactGroup = ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet", bool deleteMe = true, bool? deleteMe2 = true, Guid? myGuid = null, DateOnly? myDateOnly = null, byte[]? myByteArray = null)
    {
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori(personCategory, incidentDate, externalIdentifier));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori(personCategory, incidentDate, externalIdentifier));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithPersonCategory(personCategory, correctionComment, incidentDate));
        return this;
    }

    //[Description("System2System Identity")]
    //public ICrossDomainTestPersonBuilder WithSystem2SystemIdentity(string subjectserialnumber = null)
    //{
    //    _testIdentityCreatorActions.Add(creator => creator?
    //        .WithSystem2SystemUser(true)
    //        .WithIdentityKey(subjectserialnumber ?? Guid.NewGuid().ToString("D"))
    //        .WithDisplayName("System to System Test Identity")
    //        .AsActiveIdentity()
    //        .WithLastLogon(DateTime.Today.AddMinutes(-30)));

    //    return this;
    //}

    public async Task<TestPerson> Build(IContainerEnvironment containerEnvironment, ISecurityContext securityContext, DateTime expiryDateTime, CancellationToken cancellationToken)
    {
        var invocations = _invocations.ToList();
        var builderInstructions = BuilderInstructionExtractor.ExtractInstructions(invocations);
        string json = JsonSerializer.Serialize(builderInstructions, new JsonSerializerOptions { WriteIndented = true });

        // --- Forudsætninger og standard-actions (holdes samlet for overblik) ---
        // Tilføj basis-opsætning kun ét sted
        _jobSearchTestPersonCreatorActions.Add(c =>
            c?.WithPersonName(_personName.GivenName, _personName.MiddleName, _personName.Surname));

        _jobSearchTestPersonCreatorActions.Add(c =>
            c?.WithPersonAddress(
                _personAddress.CoName,
                _personAddress.MailDeliverySublocationIdentifier,
                _personAddress.StreetName,
                _personAddress.StreetNameAbbreviated,
                _personAddress.StreetBuildingIdentifier,
                _personAddress.FloorIdentifier,
                _personAddress.SuiteIdentifier,
                _personAddress.DistrictSubdivisionIdentifier,
                _personAddress.PostOfficeBoxIdentifier,
                _personAddress.PostCodeIdentifier,
                _personAddress.DistrictName,
                _personAddress.MunicipalityCode,
                _personAddress.Latitude,
                _personAddress.Longitude,
                _personAddress.ProtectedStartDate,
                _personAddress.ProtectedEndDate));

        var municipalityCodeParsed = int.Parse(_municipalityCode);
        _borgerKommunikationTestPersonCreatorActions.Add(c =>
            c?.WithMasterData(
                personstatusId: _personCivilRegistrationStatus,
                bopaelskommunekode: municipalityCodeParsed,
                fornavne: _personName.GivenName,
                efternavn: _personName.Surname,
                mellemnavn: _personName.MiddleName,
                husnummer: _personAddress.StreetBuildingIdentifier,
                vejnavn: _personAddress.StreetName,
                bygningsnummer: _personAddress.StreetBuildingIdentifier,
                bynavn: _personAddress.DistrictName,
                breddegrad: _personAddress.Latitude,
                laengdegrad: _personAddress.Longitude,
                landekode: null,
                nordiskBorger: true,
                postnummer: _personAddress.PostCodeIdentifier,
                postdistrikt: _personAddress.DistrictName));

        // --- Opret creators (kun hvis miljøet er aktivt) ---
        static T? InitializeCreator<T>(bool enabled, Func<T> factory) where T : class => enabled ? factory() : null;

        var jobSearch = InitializeCreator(containerEnvironment.ActiveEnvironments.HasJobSearch, () => new JobSearchTestPersonCreatorFactory().Create(containerEnvironment.JobSearch));
        var eksternKommunikation = InitializeCreator(containerEnvironment.ActiveEnvironments.HasEksternKommunikation, () => new EksternKommunikationTestPersonCreatorFactory().Create(containerEnvironment.EksternKommunikation));
        var eksterneData = InitializeCreator(containerEnvironment.ActiveEnvironments.HasEksterneData, () => new EksterneDataTestPersonCreatorFactory().Create(containerEnvironment.EksterneData));
        var borgerKommunikation = InitializeCreator(containerEnvironment.ActiveEnvironments.HasBorgerkommunikation, () => new BorgerkommunikationTestPersonCreatorFactory().Create(containerEnvironment.Borgerkommunikation));
        var visiteringOgStatus = InitializeCreator(containerEnvironment.ActiveEnvironments.HasVisiteringOgStatus, () => new VisiteringOgStatusTestPersonCreatorFactory().Create(containerEnvironment.VisiteringOgStatus));
        var kontaktforloeb = InitializeCreator(containerEnvironment.ActiveEnvironments.HasKontaktforloeb, () => new KontaktforloebTestPersonCreatorFactory().Create(containerEnvironment.Kontaktforloeb));
        var borgerindsats = InitializeCreator(containerEnvironment.ActiveEnvironments.HasBorgerindsats, () => new BorgerindsatsTestPersonCreatorFactory().Create(containerEnvironment.Borgerindsats));
        var virksomhedsIndsats = InitializeCreator(containerEnvironment.ActiveEnvironments.HasVirksomhedsIndsats, () => new VirksomhedsIndsatsTestPersonCreatorFactory().Create(containerEnvironment.VirksomhedsIndsats));
        var match = InitializeCreator(containerEnvironment.ActiveEnvironments.HasMatch, () => new MatchTestPersonCreatorFactory().Create(containerEnvironment.Match));
        var ydelsesudstilling = InitializeCreator(containerEnvironment.ActiveEnvironments.HasYdelsesudstilling, () => new YdelsesudstillingTestPersonCreatorFactory().Create(containerEnvironment.Ydelsesudstilling));
        var medlemskabstilknytning = InitializeCreator(containerEnvironment.ActiveEnvironments.HasMedlemskabstilknytning, () => new MedlemskabstilknytningTestPersonCreator(containerEnvironment.Medlemskabstilknytning.Database.GetConnectionString(true)));

        // Liste over creators bruges til CPR-tjek
        IEnumerable<ITestPersonCreator?> allCreators = [jobSearch, eksternKommunikation, eksterneData, borgerKommunikation, visiteringOgStatus, kontaktforloeb, borgerindsats, virksomhedsIndsats, match, ydelsesudstilling, medlemskabstilknytning];

        // --- CPR-generation ---
        ICprGenerator cprGenerator = new RandomCprGenerator();
        string cpr = _cpr ?? await cprGenerator.Generate(_minAge ?? 15, _maxAge ?? 70, async x => await DoesPersonAlreadyExist(x, allCreators));

        await SavePersonInStarToolsDb(containerEnvironment, securityContext, expiryDateTime, cpr, builderInstructions, cancellationToken);

        // --- Start alle creators parallelt (kun de aktive) ---
        var tasks = new List<Task>
        {
            RunCreatorAsync(jobSearch, _jobSearchTestPersonCreatorActions, nameof(IJobSearchTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(eksternKommunikation, _eksternKommunikationTestPersonCreatorActions, nameof(IEksternKommunikationTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(eksterneData, _eksterneDataTestPersonCreatorActions, nameof(IEksterneDataTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(borgerKommunikation, _borgerKommunikationTestPersonCreatorActions, nameof(IBorgerkommunikationTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(visiteringOgStatus, _visiteringOgStatusTestPersonCreatorActions, nameof(IVisiteringOgStatusTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(kontaktforloeb, _kontaktforloebTestPersonCreatorActions, nameof(IKontaktforloebTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(borgerindsats, _borgerindsatsTestPersonCreatorActions, nameof(IBorgerindsatsTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(virksomhedsIndsats, _virksomhedsIndsatsTestPersonCreatorActions, nameof(IVirksomhedsIndsatsTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(match, _matchTestPersonCreatorActions, nameof(IMatchTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(ydelsesudstilling, _ydelsesudstillingTestPersonCreatorActions, nameof(IYdelsesudstillingTestPersonCreator), cancellationToken, securityContext, cpr),
            RunCreatorAsync(medlemskabstilknytning, _medlemskabstilknytningTestPersonCreatorActions, nameof(IMedlemskabstilknytningTestPersonCreator), cancellationToken, securityContext, cpr),
            // RunCreatorAsync(testIdentityCreator, _testIdentityCreatorActions, nameof(ITestIdentityCreator))
        }
        .Where(t => t is not null)!
        .ToList();



        await Task.WhenAll(tasks);

        return new TestPerson(cpr, _jobCenterCode, _unemploymentFundCode);
    }

    private static async Task SavePersonInStarToolsDb(IContainerEnvironment containerEnvironment, ISecurityContext securityContext, DateTime expiryDateTime, string cpr, IEnumerable<BuilderInstruction> builderInstructions, CancellationToken cancellationToken)
    {
        string connectionString = containerEnvironment.StarTools.Database.GetConnectionString(false);
        ISyntheticPersonStorage syntheticPersonStorage = SyntheticPersonStorageFactory.Create(connectionString);

        await syntheticPersonStorage
            .CreatePerson(new SyntheticPerson
            {
                CivilRegistrationIdentifier = cpr,
                CreatedBy = securityContext,
                CreatedDateTime = DateTime.Now,
                ExpiryDateTime = expiryDateTime,
                BuilderInstructions = builderInstructions
            }, cancellationToken);
    }

    private async Task RunCreatorAsync<T>(T? creator, List<Action<T?>> actions, string creatorName, CancellationToken cancellationToken, ISecurityContext securityContext, string cpr) where T : class, ITestPersonCreator
    {
        if (creator is null)
        {
            return;
        }

        StarApplication application = CreateApplicationMapper.GetApplicationForCreatorType<T>();
        Console.WriteLine($"Starting {application} for CPR: {cpr}");
        Stopwatch stopwatch = Stopwatch.StartNew();
        OnTestPersonCreatorStarted(application, cpr);

        // Konfigurer
        foreach (var action in actions)
        {
            action(creator);
        }

        // Kør
        await creator.Create(new BuilderInput(cpr), cancellationToken, securityContext);

        // Publicér event når færdig
        OnTestPersonCreatorCompleted(application, cpr, stopwatch.Elapsed);
    }


    private static async Task<bool> DoesPersonAlreadyExist(string cpr, IEnumerable<ITestPersonCreator?> creators)
    {
        var results = await Task.WhenAll(creators.Where(c => c != null).Select(c => c!.PersonExists(cpr)));
        return results.Any(x => x); // if any creator finds the person, we consider that the person exists
    }

    private record PersonName
    {
        public required string GivenName { get; init; }
        public string? MiddleName { get; init; }
        public required string Surname { get; init; }
    }

    private record PersonAddress
    {
        public required string CoName { get; init; }
        public required string MailDeliverySublocationIdentifier { get; init; }
        public required string StreetName { get; init; }
        public required string StreetNameAbbreviated { get; init; }
        public required string StreetBuildingIdentifier { get; init; }
        public required string FloorIdentifier { get; init; }
        public required string SuiteIdentifier { get; init; }
        public required string DistrictSubdivisionIdentifier { get; init; }
        public short? PostOfficeBoxIdentifier { get; init; }
        public required string PostCodeIdentifier { get; init; }
        public required string DistrictName { get; init; }
        public required short MunicipalityCode { get; init; }
        public DateTime? ProtectedStartDate { get; init; }
        public DateTime? ProtectedEndDate { get; init; }
        public double? Latitude { get; init; }
        public double? Longitude { get; init; }
    }

}
