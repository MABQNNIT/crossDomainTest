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
    private readonly IJobSearchTestPersonCreator? _jobSearchTestPersonCreator;
    private readonly IEksternKommunikationTestPersonCreator? _eksternKommunikationTestPersonCreator;
    private readonly IEksterneDataTestPersonCreator? _eksterneDataTestPersonCreator;
    private readonly IBorgerkommunikationTestPersonCreator? _borgerKommunikationTestPersonCreator;
    private readonly IVisiteringOgStatusTestPersonCreator? _visiteringOgStatusTestPersonCreator;
    private readonly IKontaktforloebTestPersonCreator? _kontaktforloebTestPersonCreator;
    private readonly IBorgerindsatsTestPersonCreator? _borgerindsatsTestPersonCreator;
    private readonly IVirksomhedsIndsatsTestPersonCreator? _virksomhedsIndsatsTestPersonCreator;
    private readonly IMatchTestPersonCreator? _matchTestPersonCreator;
    private readonly IYdelsesudstillingTestPersonCreator? _ydelsesudstillingTestPersonCreator;
    private readonly IBrokerServicesTestPersonCreator? _brokerServicesTestPersonCreator;
    
    private TestPersonBuilder(IContainerEnvironment? containerEnvironment)
    {
        _brokerServicesTestPersonCreator = containerEnvironment?.BrokerServicesDb is null
           ? null
           : new BrokerServicesTestPersonCreator(containerEnvironment.BrokerServicesDb.GetConnectionString(true));

        _jobSearchTestPersonCreator = containerEnvironment?.JobSearch?.Database is null
            ? null
            : new JobSearchTestPersonCreatorFactory().Create(containerEnvironment.JobSearch!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _eksternKommunikationTestPersonCreator = containerEnvironment?.EksternKommunikation?.Database is null
            ? null
            : new EksternKommunikationTestPersonCreatorFactory().Create(containerEnvironment.EksternKommunikation!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _eksterneDataTestPersonCreator = containerEnvironment?.EksterneData?.Database is null
            ? null
            : new EksterneDataTestPersonCreatorFactory().Create(containerEnvironment.EksterneData!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _borgerKommunikationTestPersonCreator = containerEnvironment?.Borgerkommunikation?.Database is null
           ? null
           : new BorgerkommunikationTestPersonCreatorFactory().Create(containerEnvironment.Borgerkommunikation!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _visiteringOgStatusTestPersonCreator = containerEnvironment?.VisiteringOgStatus?.Database is null
            ? null
            : new VisiteringOgStatusTestPersonCreatorFactory().Create(containerEnvironment.VisiteringOgStatus!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _kontaktforloebTestPersonCreator = containerEnvironment?.Kontaktforloeb?.Database is null
            ? null
            : new KontaktforloebTestPersonCreatorFactory().Create(containerEnvironment.Kontaktforloeb!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _borgerindsatsTestPersonCreator = containerEnvironment?.Borgerindsats?.Database is null
            ? null
            : new BorgerindsatsTestPersonCreatorFactory().Create(containerEnvironment.Borgerindsats!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _virksomhedsIndsatsTestPersonCreator = containerEnvironment?.VirksomhedsIndsats?.Database is null
            ? null
            : new VirksomhedsIndsatsTestPersonCreatorFactory().Create(containerEnvironment.VirksomhedsIndsats!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _matchTestPersonCreator = containerEnvironment?.Match?.Database is null
            ? null
            : new MatchTestPersonCreatorFactory().Create(containerEnvironment.Match!.Database!.GetConnectionString(true, x => x.DeployCredentials));

        _ydelsesudstillingTestPersonCreator = containerEnvironment?.Ydelsesudstilling?.Database is null
            ? null
            : new YdelsesudstillingTestPersonCreatorFactory().Create(containerEnvironment.Ydelsesudstilling!.Database!.GetConnectionString(true, x => x.DeployCredentials));
    }

    public static TestPersonBuilder Create(IContainerEnvironment environment)
    {
        return new TestPersonBuilder(environment);
    }

    public static TestPersonBuilder NoTestPerson()
    {
        return new TestPersonBuilder(null);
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
        _jobSearchTestPersonCreator.WithMunicipality(municipality);
        _eksternKommunikationTestPersonCreator.WithMunicipality(municipality);
        return this;
    }

    [Description("Person statuskode")]
    public TestPersonBuilder WithPersonCivilRegistrationStatus(PersonCivilRegistrationStatusType personCivilRegistrationStatus)
    {
        _jobSearchTestPersonCreator?.WithPersonCivilRegistrationStatusType((JobSearch.Cv.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _borgerKommunikationTestPersonCreator?.WithPersonCivilRegistrationStatusType((Borgerkommunikation.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _visiteringOgStatusTestPersonCreator?.WithPersonCivilRegistrationStatusType((VisiteringOgStatus.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _kontaktforloebTestPersonCreator?.WithPersonCivilRegistrationStatusType((Kontaktforloeb.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _borgerindsatsTestPersonCreator?.WithPersonCivilRegistrationStatusType((Borgerindsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _virksomhedsIndsatsTestPersonCreator?.WithPersonCivilRegistrationStatusType((VirksomhedsIndsats.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);
        _matchTestPersonCreator?.WithPersonCivilRegistrationStatusType((Match.DomainModel.CodeLists.Static.PersonCivilRegistrationStatusTypeCodeList)personCivilRegistrationStatus);

        return this;
    }

    [Description("I JobSearch")]
    public TestPersonBuilder InJobSearch(Action<IJobSearchTestPersonCreator> action)
    {
        if (_jobSearchTestPersonCreator != null)
        {
            action(_jobSearchTestPersonCreator);
        }
        return this;
    }

    [Description("I EksternKommunikation")]
    public TestPersonBuilder InEksternKommunikation(Action<IEksternKommunikationTestPersonCreator> action)
    {
        if (_eksternKommunikationTestPersonCreator != null)
        {
            action(_eksternKommunikationTestPersonCreator);
        }
        return this;
    }

    [Description("I EksterneData")]
    public TestPersonBuilder InEksterneData(Action<IEksterneDataTestPersonCreator> action)
    {
        if (_eksterneDataTestPersonCreator != null)
        {
            action(_eksterneDataTestPersonCreator);
        }
        return this;
    }

    [Description("I Borgerkommunikation")]
    public TestPersonBuilder InBorgerkommunikation(Action<IBorgerkommunikationTestPersonCreator> action)
    {
        if (_borgerKommunikationTestPersonCreator != null)
        {
            action(_borgerKommunikationTestPersonCreator);
        }
        return this;
    }

    [Description("I VisiteringOgStatus")]
    public TestPersonBuilder InVisiteringOgStatus(Action<IVisiteringOgStatusTestPersonCreator> action)
    {
        if (_visiteringOgStatusTestPersonCreator != null)
        {
            action(_visiteringOgStatusTestPersonCreator);
        }
        return this;
    }

    [Description("I Kontaktforloeb")]
    public TestPersonBuilder InKontaktforloeb(Action<IKontaktforloebTestPersonCreator> action)
    {
        if (_kontaktforloebTestPersonCreator != null)
        {
            action(_kontaktforloebTestPersonCreator);
        }
        return this;
    }

    [Description("I Borgerindsats")]
    public TestPersonBuilder InBorgerindsats(Action<IBorgerindsatsTestPersonCreator> action)
    {
        if (_borgerindsatsTestPersonCreator != null)
        {
            action(_borgerindsatsTestPersonCreator);
        }
        return this;
    }

    [Description("I Virksomhedsindsats")]
    public TestPersonBuilder InVirksomhedsIndsats(Action<IVirksomhedsIndsatsTestPersonCreator> action)
    {
        if (_virksomhedsIndsatsTestPersonCreator != null)
        {
            action(_virksomhedsIndsatsTestPersonCreator);
        }
        return this;
    }

    [Description("I Match")]
    public TestPersonBuilder InMatch(Action<IMatchTestPersonCreator> action)
    {
        if (_matchTestPersonCreator != null)
        {
            action(_matchTestPersonCreator);
        }
        return this;
    }

    [Description("I Ydelsesudstilling")]
    public TestPersonBuilder InYdelsesudstilling(Action<IYdelsesudstillingTestPersonCreator> action)
    {
        if (_ydelsesudstillingTestPersonCreator != null)
        {
            action(_ydelsesudstillingTestPersonCreator);
        }
        return this;
    }

    [Description("Anden aktør-henvisning")]
    public TestPersonBuilder WithExternalOperatorRun(string cvr = "12345678", string jobCenterCode = "10100", DateTime? startDate = null, DateTime? endDate = null)
    {
        DateTime startDateToInsert = startDate ?? DateTime.Today.AddMonths(-1);
        DateTime endDateToInsert = endDate ?? DateTime.Today.AddDays(1);
        _brokerServicesTestPersonCreator?.WithExternalOperatorRun(cvr, "1234567890", jobCenterCode, startDateToInsert, endDateToInsert);
        InBorgerkommunikation(x => x.WithExternalOperatorRun(cvr, jobCenterCode, startDateToInsert, endDateToInsert));
        return this;
    }

    [Description("Jobcenter")]
    public TestPersonBuilder WithJobCenter(string jobCenter = "10100")
    {
        _jobCenterCode = jobCenter;
        _brokerServicesTestPersonCreator?.WithJobCenter(jobCenter);
        _jobSearchTestPersonCreator?.WithJobCenter(jobCenter);
        _eksternKommunikationTestPersonCreator?.WithJobCenter(jobCenter);
        _eksterneDataTestPersonCreator?.WithJobCenter(jobCenter);
        _borgerKommunikationTestPersonCreator?.WithJobCenter(jobCenter);
        _visiteringOgStatusTestPersonCreator?.WithJobCenter(jobCenter);
        _kontaktforloebTestPersonCreator?.WithJobCenter(jobCenter);
        _borgerindsatsTestPersonCreator?.WithJobCenter(jobCenter);
        _virksomhedsIndsatsTestPersonCreator?.WithJobCenter(int.Parse(jobCenter));
        _ydelsesudstillingTestPersonCreator?.WithJobCenter(int.Parse(jobCenter));
        _borgerKommunikationTestPersonCreator?.WithJobCenter(jobCenter);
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
        _brokerServicesTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _jobSearchTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _eksternKommunikationTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _visiteringOgStatusTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _kontaktforloebTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _virksomhedsIndsatsTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        _ydelsesudstillingTestPersonCreator?.WithUnemploymentFund(int.Parse(unemploymentFund), startDate, endDate);
        _borgerKommunikationTestPersonCreator?.InUnemploymentFund(int.Parse(unemploymentFund));
        _borgerindsatsTestPersonCreator?.WithUnemploymentFund(unemploymentFund, startDate, endDate);
        return this;
    }

    [Description("CV")]
    public TestPersonBuilder WithCv()
    {
        _jobSearchTestPersonCreator?.WithCv(x => x.WithEverydayLifeInfo());
        return this;
    }

    [Description("Borgerens navn")]
    public TestPersonBuilder WithPersonName(string givenName = "John", string? middleName = null, string surname = "Doe")
    {
        _jobSearchTestPersonCreator?.WithPersonName(givenName, middleName, surname);
        return this;
    }

    [Description("Adresse")]
    public TestPersonBuilder WithPersonAddress(string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
    {
        _jobSearchTestPersonCreator?.WithPersonAddress(streetName: streetName, streetBuildingIdentifier: streetBuildingIdentifier, postCodeIdentifier: postCodeIdentifier, districtName: districtName);
        return this;
    }

    [Description("Adresse")]
    public TestPersonBuilder WithPersonAddress(string coName = "C/O", string mailDeliverySublocationIdentifier = "Rundetårn", string streetName = "Købmagergade", string streetNameAbbreviated = "Gågade", string streetBuildingIdentifier = "52A", string floorIdentifier = "ST", string suiteIdentifier = "th", string districtSubdivisionIdentifier = "Hovedstaden", short? postOfficeBoxIdentifier = 9999, string postCodeIdentifier = "1150", string districtName = "København K", short municipalityCode = 101, DateTime? protectedStartDate = null, DateTime? protectedEndDate = null)
    {
        _jobSearchTestPersonCreator?.WithPersonAddress(coName, mailDeliverySublocationIdentifier, streetName, streetNameAbbreviated, streetBuildingIdentifier, floorIdentifier, suiteIdentifier, districtSubdivisionIdentifier, postOfficeBoxIdentifier, postCodeIdentifier, districtName, municipalityCode, protectedStartDate, protectedEndDate);
        return this;
    }

    [Description("Kontaktgruppe")]
    public TestPersonBuilder WithContactGroup(ContactGroupTypeCodeList contactGroup, DateTime startDate, DateTime? endDate)
    {
        _jobSearchTestPersonCreator?.WithContactGroup((JobSearch.Cv.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);
        _eksternKommunikationTestPersonCreator?.WithContactGroup((EksternKommunikation.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);
        _borgerKommunikationTestPersonCreator?.WithContactGroup((Borgerkommunikation.DomainModel.CodeLists.Static.KontaktgruppeTypeCodeList)contactGroup, startDate, endDate);
        _visiteringOgStatusTestPersonCreator?.WithContactGroup(contactGroup, startDate, endDate);
        _kontaktforloebTestPersonCreator?.WithKontaktgruppe((Kontaktforloeb.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);
        _borgerindsatsTestPersonCreator?.WithContactGroup((Borgerindsats.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup);
        _virksomhedsIndsatsTestPersonCreator?.InContactGroup((VirksomhedsIndsats.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);
        _ydelsesudstillingTestPersonCreator?.WithContactGroup((Ydelsesudstilling.DomainModel.CodeLists.Static.ContactGroupTypeCodeList)contactGroup, startDate, endDate);

        return this;
    }

    [Description("Personkategori")]
    public TestPersonBuilder WithPersonCategory(PersonCategoryTypeCodeList personCategory, DateTime? incidentDate = null, Guid? externalIdentifier = null, string correctionComment = "Personkategori rettet")
    {
        _kontaktforloebTestPersonCreator?.WithPersonkategori((Kontaktforloeb.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList)personCategory, incidentDate, externalIdentifier);
        _borgerindsatsTestPersonCreator?.WithPersonkategori((Borgerindsats.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList)personCategory, incidentDate, externalIdentifier);
        _visiteringOgStatusTestPersonCreator?.WithPersonCategory((VisiteringOgStatus.CodeLists.PersonCategoryTypeCodeList)personCategory, correctionComment, incidentDate);

        return this;
    }

    public async Task<TestPerson> Build(IContainerEnvironment environment)
    {
        ICprGenerator cprGenerator = new FakeCprGenerator();

        string cpr = _cpr ?? cprGenerator.Generate(_minAge ?? 15, _maxAge ?? 150, cpr => false);

        ISecurityContext securityContext = new SecurityContextBuilder()
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("CrossDomainTest", "CrossDomainTest", null, RequestUserTypeCodeList.Caseworker)
            .Build();

        IBuilderInput input = new BuilderInput(cpr);
        Task? jobSearchTask = _jobSearchTestPersonCreator?.Create(input, securityContext);
        Task? eksternKommunikationTask = _eksternKommunikationTestPersonCreator?.Create(input, securityContext);
        Task? eksterneDataTask = _eksterneDataTestPersonCreator?.Create(input, securityContext);
        Task? borgerKommunikationTask = _borgerKommunikationTestPersonCreator?.Create(input, securityContext);
        Task? visiteringOgStatusTask = _visiteringOgStatusTestPersonCreator?.Create(input, securityContext);
        Task? kontaktforloebTask = _kontaktforloebTestPersonCreator?.Create(input, securityContext);
        Task? borgerindsatsTask = _borgerindsatsTestPersonCreator?.Create(input, securityContext);
        Task? virksomhedsIndsatsTask = _virksomhedsIndsatsTestPersonCreator?.Create(input, securityContext);
        Task? matchTask = _matchTestPersonCreator?.Create(input, securityContext);
        Task? ydelsesudstillingTask = _ydelsesudstillingTestPersonCreator?.Create(input, securityContext);
        Task? brokerServicesTask = _brokerServicesTestPersonCreator?.Create(input, securityContext);

        Task?[] tasks = { jobSearchTask, eksternKommunikationTask, borgerKommunikationTask, visiteringOgStatusTask, kontaktforloebTask, borgerindsatsTask, eksterneDataTask, virksomhedsIndsatsTask, matchTask, ydelsesudstillingTask, brokerServicesTask };
        await Task.WhenAll(tasks.Where(x => x is not null).Select(x => x!));
        
        return new TestPerson(cpr, _jobCenterCode, _unemploymentFundCode);
    }
}