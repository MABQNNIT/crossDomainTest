using Star.AuthAccessEngine.CodeLists;
using Star.AuthAccessEngine.CrossDomainTest;
using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.CodeListEnums;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;
using System.ComponentModel;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class TestPersonBuilder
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
    private readonly List<Action<IBrokerServicesTestPersonCreator?>> _brokerServicesTestPersonCreatorActions = new();
    private readonly List<Action<ITestIdentityCreator?>> _testIdentityCreatorActions = new();

    private TestPersonBuilder()
    {
    }

    public static TestPersonBuilder Create()
    {
        return new TestPersonBuilder();
    }

    //This factory is only made to improve readability in the test.
    public static TestPersonBuilder NoTestPerson()
    {
        return Create();
    }

    [Description("Cpr")]
    public TestPersonBuilder WithCpr(string cpr)
    {
        _cpr = cpr;
        return this;
    }

    [Description("Alder")]
    public TestPersonBuilder WithAge(int age)
    {
        return WithAge(age, age);
    }

    [Description("Alder")]
    public TestPersonBuilder WithAge(int minAge, int maxAge)
    {
        _minAge = minAge;
        _maxAge = maxAge;
        return this;
    }

    [Description("Kommunetilknytning")]
    public TestPersonBuilder WithMunicipality(string municipality)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithMunicipality(municipality));

        return this;
    }

    [Description("Person statuskode")]
    public TestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusType personCivilRegistrationStatus)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((JobSearch.Cv.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((Borgerkommunikation.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((VisiteringOgStatus.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((Kontaktforloeb.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((Borgerindsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((VirksomhedsIndsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));
        _matchTestPersonCreatorActions.Add(creator => creator?.WithPersonCivilRegistrationStatusType((Match.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus));

        return this;
    }

    [Description("I JobSearch")]
    public TestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action)
    {
        _jobSearchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksternKommunikation")]
    public TestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action)
    {
        _eksternKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I EksterneData")]
    public TestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action)
    {
        _eksterneDataTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerkommunikation")]
    public TestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action)
    {
        _borgerKommunikationTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I VisiteringOgStatus")]
    public TestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action)
    {
        _visiteringOgStatusTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Kontaktforloeb")]
    public TestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action)
    {
        _kontaktforloebTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Borgerindsats")]
    public TestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action)
    {
        _borgerindsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Virksomhedsindsats")]
    public TestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action)
    {
        _virksomhedsIndsatsTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Match")]
    public TestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action)
    {
        _matchTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I Ydelsesudstilling")]
    public TestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action)
    {
        _ydelsesudstillingTestPersonCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("I AuthAccessEngine")]
    public TestPersonBuilder InAuthAccessEngine(Action<ITestIdentityCreator> action)
    {
        _testIdentityCreatorActions.Add(x => { if (x is not null) { action(x); } });
        return this;
    }

    [Description("Anden aktør-henvisning")]
    public TestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime startDateToInsert = startDate ?? DateTime.Today.AddMonths(-1);
        DateTime endDateToInsert = endDate ?? DateTime.Today.AddDays(1);
        _brokerServicesTestPersonCreatorActions.Add(creator => creator?.WithExternalOperatorRun(cvr, "1234567890", jobCenterCode, startDateToInsert, endDateToInsert));
        InBorgerkommunikation(creator => creator?.WithExternalOperatorRun(cvr, jobCenterCode, startDateToInsert, endDateToInsert));

        return this;
    }

    [Description("Jobcenter")]
    public TestPersonBuilder WithJobCenter(string jobCenter = "10100")
    {
        _jobCenterCode = jobCenter;
        _brokerServicesTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _eksterneDataTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(jobCenter));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(int.Parse(jobCenter)));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithJobCenter(int.Parse(jobCenter)));
        return this;
    }

    [Description("A-kasse")]
    public TestPersonBuilder WithUnemploymentFund(string unemploymentFund = "42")
    {
        return WithUnemploymentFund(unemploymentFund, DateTime.Today.AddDays(-1), null);
    }

    [Description("A-kasse")]
    public TestPersonBuilder WithUnemploymentFund(string unemploymentFund, DateTime startDate, DateTime? endDate = null)
    {
        _unemploymentFundCode = unemploymentFund;

        _brokerServicesTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(int.Parse(unemploymentFund), startDate, endDate));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.InUnemploymentFund(int.Parse(unemploymentFund)));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithUnemploymentFund(unemploymentFund, startDate, endDate));

        return this;
    }

    [Description("CV")]
    public TestPersonBuilder WithDefaultCv()
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithCv(cv => cv.WithEverydayLifeInfo()));
        return this;
    }

    [Description("Borgerens navn")]
    public TestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe")
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonName(givenName, middleName, surname));
        return this;
    }

    [Description("Adresse")]
    public TestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonAddress(streetName: streetName, streetBuildingIdentifier: streetBuildingIdentifier, postCodeIdentifier: postCodeIdentifier, districtName: districtName));
        return this;
    }

    [Description("Adresse")]
    public TestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithPersonAddress(coName, mailDeliverySublocationIdentifier, streetName, streetNameAbbreviated, streetBuildingIdentifier, floorIdentifier, suiteIdentifier, districtSubdivisionIdentifier, postOfficeBoxIdentifier, postCodeIdentifier, districtName, municipalityCode, protectedStartDate, protectedEndDate));
        return this;
    }

    [Description("Kontaktgruppe")]
    public TestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate)
    {
        _jobSearchTestPersonCreatorActions.Add(creator => creator?.WithContactGroup((JobSearch.Cv.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate));
        _eksternKommunikationTestPersonCreatorActions.Add(creator => creator?.WithContactGroup((EksternKommunikation.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate));
        _borgerKommunikationTestPersonCreatorActions.Add(creator => creator?.WithContactGroup((Borgerkommunikation.DomainModel.CodeLists.Static.KontaktgruppeTypeCodeList)contactGroup, startDate, endDate));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithContactGroup(contactGroup, startDate, endDate));
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithKontaktgruppe((Kontaktforloeb.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithContactGroup((Borgerindsats.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup));
        _virksomhedsIndsatsTestPersonCreatorActions.Add(creator => creator?.InContactGroup((VirksomhedsIndsats.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate));
        _ydelsesudstillingTestPersonCreatorActions.Add(creator => creator?.WithContactGroup((Ydelsesudstilling.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate));

        return this;
    }

    [Description("Personkategori")]
    public TestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet")
    {
        _kontaktforloebTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori((Kontaktforloeb.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList)personCategory, incidentDate, externalIdentifier));
        _borgerindsatsTestPersonCreatorActions.Add(creator => creator?.WithPersonkategori((Borgerindsats.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList)personCategory, incidentDate, externalIdentifier));
        _visiteringOgStatusTestPersonCreatorActions.Add(creator => creator?.WithPersonCategory((VisiteringOgStatus.CodeLists.PersonCategoryTypeCodeList)personCategory, correctionComment, incidentDate));
        return this;
    }

    [Description("System2System Identity")]
    public TestPersonBuilder WithSystem2SystemIdentity(string subjectserialnumber = null)
    {
        _testIdentityCreatorActions.Add(creator => creator?
            .WithIdentityTypeId(IdentityTypeCodeList.System2System)
            .WithIdentityKey(subjectserialnumber ?? Guid.NewGuid().ToString("D"))
            .WithDisplayName("System to System Test Identity")
            .AsActiveIdentity()
            .WithLastLogon(DateTime.Today.AddMinutes(-30)));

        return this;
    }

    public async Task<TestPerson> Build(IContainerEnvironment containerEnvironment)
    {
        ICprGenerator cprGenerator = new FakeCprGenerator();

        string cpr = _cpr ?? cprGenerator.Generate(_minAge ?? 15, _maxAge ?? 150, _ => false);

        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("CrossDomainTest", "CrossDomainTest", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        IBuilderInput input = new BuilderInput(cpr);
        var brokerServicesTestPersonCreator = containerEnvironment.BrokerServicesDb is null ? null : new BrokerServicesTestPersonCreator(containerEnvironment.BrokerServicesDb.GetConnectionString(true));
        var jobSearchTestPersonCreator = containerEnvironment.JobSearch.Database is null ? null : new JobSearchTestPersonCreatorFactory().Create(containerEnvironment.JobSearch.Database.GetConnectionString(true, x => x.DeployCredentials));
        var eksternKommunikationTestPersonCreator = containerEnvironment.EksternKommunikation.Database is null ? null : new EksternKommunikationTestPersonCreatorFactory().Create(containerEnvironment.EksternKommunikation.Database.GetConnectionString(true, x => x.DeployCredentials));
        var eksterneDataTestPersonCreator = containerEnvironment.EksterneData.Database is null ? null : new EksterneDataTestPersonCreatorFactory().Create(containerEnvironment.EksterneData.Database.GetConnectionString(true, x => x.DeployCredentials));
        var borgerKommunikationTestPersonCreator = containerEnvironment.Borgerkommunikation.Database is null ? null : new BorgerkommunikationTestPersonCreatorFactory().Create(containerEnvironment.Borgerkommunikation.Database.GetConnectionString(true, x => x.DeployCredentials));
        var visiteringOgStatusTestPersonCreator = containerEnvironment.VisiteringOgStatus.Database is null ? null : new VisiteringOgStatusTestPersonCreatorFactory().Create(containerEnvironment.VisiteringOgStatus.Database.GetConnectionString(true, x => x.DeployCredentials));
        var kontaktforloebTestPersonCreator = containerEnvironment.Kontaktforloeb?.Database is null ? null : new KontaktforloebTestPersonCreatorFactory().Create(containerEnvironment.Kontaktforloeb.Database.GetConnectionString(true, x => x.DeployCredentials));
        var borgerindsatsTestPersonCreator = containerEnvironment.Borgerindsats?.Database is null ? null : new BorgerindsatsTestPersonCreatorFactory().Create(containerEnvironment.Borgerindsats.Database.GetConnectionString(true, x => x.DeployCredentials));
        var virksomhedsIndsatsTestPersonCreator = containerEnvironment.VirksomhedsIndsats.Database is null ? null : new VirksomhedsIndsatsTestPersonCreatorFactory().Create(containerEnvironment.VirksomhedsIndsats.Database.GetConnectionString(true, x => x.DeployCredentials));
        var matchTestPersonCreator = containerEnvironment.Match?.Database is null ? null : new MatchTestPersonCreatorFactory().Create(containerEnvironment.Match.Database.GetConnectionString(true, x => x.DeployCredentials));
        var ydelsesudstillingTestPersonCreator = containerEnvironment.Ydelsesudstilling.Database is null ? null : new YdelsesudstillingTestPersonCreatorFactory().Create(containerEnvironment.Ydelsesudstilling.Database.GetConnectionString(true, x => x.DeployCredentials));
        var testIdentityCreator = containerEnvironment.AuthAccess.Database is null ? null : new TestIdentityCreatorFactory().Create(containerEnvironment.AuthAccess.Database.GetConnectionString(true, x => x.DeployCredentials));

        _brokerServicesTestPersonCreatorActions.ForEach(action => action(brokerServicesTestPersonCreator));
        _jobSearchTestPersonCreatorActions.ForEach(action => action(jobSearchTestPersonCreator));
        _eksternKommunikationTestPersonCreatorActions.ForEach(action => action(eksternKommunikationTestPersonCreator));
        _eksterneDataTestPersonCreatorActions.ForEach(action => action(eksterneDataTestPersonCreator));
        _borgerKommunikationTestPersonCreatorActions.ForEach(action => action(borgerKommunikationTestPersonCreator));
        _visiteringOgStatusTestPersonCreatorActions.ForEach(action => action(visiteringOgStatusTestPersonCreator));
        _kontaktforloebTestPersonCreatorActions.ForEach(action => action(kontaktforloebTestPersonCreator));
        _borgerindsatsTestPersonCreatorActions.ForEach(action => action(borgerindsatsTestPersonCreator));
        _virksomhedsIndsatsTestPersonCreatorActions.ForEach(action => action(virksomhedsIndsatsTestPersonCreator));
        _matchTestPersonCreatorActions.ForEach(action => action(matchTestPersonCreator));
        _ydelsesudstillingTestPersonCreatorActions.ForEach(action => action(ydelsesudstillingTestPersonCreator));
        _testIdentityCreatorActions.ForEach(action => action(testIdentityCreator));

        Task? jobSearchTask = jobSearchTestPersonCreator?.Create(input, securityContext);
        Task? eksternKommunikationTask = eksternKommunikationTestPersonCreator?.Create(input, securityContext);
        Task? eksterneDataTask = eksterneDataTestPersonCreator?.Create(input, securityContext);
        Task? borgerKommunikationTask = borgerKommunikationTestPersonCreator?.Create(input, securityContext);
        Task? visiteringOgStatusTask = visiteringOgStatusTestPersonCreator?.Create(input, securityContext);
        Task? kontaktforloebTask = kontaktforloebTestPersonCreator?.Create(input, securityContext);
        Task? borgerindsatsTask = borgerindsatsTestPersonCreator?.Create(input, securityContext);
        Task? virksomhedsIndsatsTask = virksomhedsIndsatsTestPersonCreator?.Create(input, securityContext);
        Task? matchTask = matchTestPersonCreator?.Create(input, securityContext);
        Task? ydelsesudstillingTask = ydelsesudstillingTestPersonCreator?.Create(input, securityContext);
        Task? brokerServicesTask = brokerServicesTestPersonCreator?.Create(input, securityContext);
        Task? authAccessEngineTask = testIdentityCreator?.Create(input, securityContext);

        Task?[] tasks = { jobSearchTask, eksternKommunikationTask, borgerKommunikationTask, visiteringOgStatusTask, kontaktforloebTask, borgerindsatsTask, eksterneDataTask, virksomhedsIndsatsTask, matchTask, ydelsesudstillingTask, brokerServicesTask, authAccessEngineTask };
        await Task.WhenAll(tasks.Where(x => x is not null).Select(x => x!));

        return new TestPerson(cpr, _jobCenterCode, _unemploymentFundCode);
    }
}