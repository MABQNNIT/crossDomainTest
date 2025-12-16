using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.Indkaldelse;
using Star.Kontaktforloeb.ClientApi.V2.Indkaldelse;
using Star.Kontaktforloeb.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.Absence;
using Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration;
using static Star.CrossDomainTest.Infrastructure.Browsers;
using static Star.CrossDomainTest.Tests.Devices;



namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest"), Category("Jobnet")]
public class JobnetTest : TestBase
{
    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    //[Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithUserNameAndPasswordWithSyntheticPerson()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            var userNameAndPassword = await executor.InKomposit().AsStar().Call(x => x.UsernamePassword.V1.CreateUsernamePassword());

            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userNameAndPassword.ReturnValue.Username, userNameAndPassword.ReturnValue.Password));
            await findJobForside.WaitForPageToLoad();

            // Verificer at borger er logget ind ved at tjekke efter tekst på forsiden
            Assert.That(await findJobForside.DoesObjectWithTestIdExist("btn-logud"), Is.True);

            await loginPage.Menu.LogUd();
        }
    }


    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    //[Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithSyntheticPerson()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password);

            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            await findJobForside.WaitForPageToLoad();

            // Verificer at borger er logget ind ved at tjekke efter tekst på forsiden
            Assert.That(await findJobForside.DoesObjectWithTestIdExist("btn-logud"), Is.True);

            await loginPage.Menu.LogUd();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    //[Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithFixedPerson(string? browser = null, string? device = null)
    {
        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson(cprs.First());

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);

            await findJobForside.WaitForPageToLoad();

            // Verificer at borger er logget ind ved at tjekke efter tekst på forsiden
            var html = await findJobForside.GetHtml();
            Assert.That(html, Does.Contain("Find Job - med Jobforslag"));
            Assert.That(await findJobForside.DoesObjectWithTestIdExist("btn-logud"), Is.True);

            await loginPage.Menu.LogUd();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6465")]
    public async Task TestJobnetCvOplysninger(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);
            //tilføj kontaktoplysninger
            ProfilKontaktoplysningerPage profilKontaktoplysningertPage = await findJobForside.Menu.OpenProfilPage(browser, device);
            ProfilKontaktoplysningerPage kontaktoplysningerPage = await profilKontaktoplysningertPage.OpenKontaktoplysninger();
            await kontaktoplysningerPage.RedigerTelefonnummer("12345678");
            //Tilføj og verificer cv oplysninger
            DitJobnetPage ditJobnetPage = await kontaktoplysningerPage.Menu.OpenDitJobnet(browser, device);
            DineCvOplysningerPage dineCvOplysningerPage = await ditJobnetPage.OpenDineCvOplysninger(browser, device);
            await dineCvOplysningerPage.OpretObligatoriskeDele();
            await dineCvOplysningerPage.TjekKontaktinformationStatus();
            await dineCvOplysningerPage.RedigerObligatoriskeDele();
            await dineCvOplysningerPage.TjekArbejdserfaringStatus();
            await dineCvOplysningerPage.TjekUddannelseStatus();
            //await dineCvOplysningerPage.TjekCvStatus();
            await dineCvOplysningerPage.SletObligatoriskeDele();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetJoblog(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            JoblogPage joblog = await findJobForside.Menu.OpenJoblog();
            await joblog.OpretJoblogObligatoriskeFelterOgFiler(/*stilling*/);

            await joblog.RedigerJoblogObligatoriskeFelter();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            KalenderOgMoederPage kalenderOgMoeder = await ditJobnetPage.OpenKalenderOgMoeder();
            await kalenderOgMoeder.KalenderOversigtSoegteJob();
            joblog = await findJobForside.Menu.OpenJoblog();
            await joblog.UpdaterStatusJoblogKort();
            await joblog.SletJobblog();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetJoblogAndenAktivitet(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            JoblogPage joblog = await findJobForside.Menu.OpenJoblog();
            await joblog.OpretAndenAktivitetObligatoriskeFelter();
            await joblog.RedigerAndenAktivitetObligatoriskeFelter();
            await joblog.SletAndenAktivitet();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6524")]
    public async Task TestDitJobmatchJSJS(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet(browser, device);
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch(browser, device);
            await ditJobmatchPage.SletAlleJsjs();
            await ditJobmatchPage.TilfoejRedigerSletJegSoegerJobSom();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("jobs-6525")]
    public async Task TestDitJobmatchAnsaettelsesbetingelser(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);

            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet(browser, device);
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch(browser, device);
            IEnumerable<JobConditionTypeCodeList[]> combinations = DitJobmatchHelper.GetValidCombinations();
            await Task.Delay(TimeSpan.FromSeconds(3));
            await ditJobmatchPage.RedigerAnsaettelsesbetingelser();
            foreach (JobConditionTypeCodeList[] combination in combinations)
            {
                await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(combination);
            }

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJob(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);
            await findJobForside.SoegningFindJob(device: device);
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobUdenLogind(string? browser = null, string? device = null)
    {

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("Tømrer", device);
            await findJobUdenLogind.SoegningFindJobUdenLogInd("Tømrer", "Odense", device);

        }
    }
    /*
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetDineOpgaver()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginpage.LogInAs(TestUsers.Tore); //Testbruger med straksbooking skal oprettes som testdata
            await loginpage.AcceptCookies();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DineOpgaverPage dineOpgaverPage = await ditJobnetPage.OpenDineOpgaver();            
            await dineOpgaverPage.GennemfoerOgTjekOpgavekortStraksbooking();

            
        }
    }
    */
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterAnsaettelsesVarighed(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.FilterAnsaettelsesVarighedFindJobUdenLogInd();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterFagomraade(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.FilterFagområdeFindJobUdenLogInd(device);

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterGeographicLocation(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.FilterGeografiskInddelingFindJobUdenLogInd();

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterArbejdstidTimeangivelse(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.FilterArbejdstidTimeangivelseFindJobUdenLogInd();

        }
    }
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterAnsaettelsesVilkaar(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.FilterAnsaettelsesVilkårFindJobUdenLogInd();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobSortering(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.SorteringFindJobUdenLogInd(device: device);

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobSoegningMarkeringMedFed(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("", device);
            await findJobUdenLogind.SøgningMarkeretMedFedFindJobUdenLogInd();

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetGemJob(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);
            var gemtJobId = await findJobForside.OpretGemtJob(device: device);
            Console.WriteLine(gemtJobId);
            GemteJobsPage gemteJobsSide = await findJobForside.Menu.OpenGemteJob(device);
            await gemteJobsSide.VerificerGemtJob(gemtJobId);


        }

    }
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    [TestCaseSource(typeof(SearchOptionsTestCases), nameof(SearchOptionsTestCases.EnrollmentCases))]
    public async Task TestJobnetTilmeld(SearchOptions testCase, string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            //SearchOptions options = SearchOptionsBuilder.Create().AsDagpengeModtager().WithEnrollmentValue("1").Build();
            var testMitIDUsername = await searchPage.GetRandomTestMitID(testCase);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(testUser);
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            //string stilling = "bager " + Guid.NewGuid();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.SletAlleJsjs();
            TilmeldOgAfmeldPage tilmeldOgAfmeld = await ditJobnetPage.OpenTilmeldogAfmeld();

            await tilmeldOgAfmeld.TilmeldTestBorger(testCase, testUser);
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    [TestCaseSource(typeof(SearchOptionsTestCases), nameof(SearchOptionsTestCases.YourTasksCases))]
    public async Task TestJobnetDineOpgaver(ICrossDomainTestPersonBuilder testCase, string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet(browser, device);
            //string stilling = "bager " + Guid.NewGuid();            
            DineOpgaverPage dineOpgaver = await ditJobnetPage.OpenDineOpgaver(device);
            await dineOpgaver.FindOpgaver();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6524")]
    public async Task TestFerie(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);

            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet(device);
            FeriePage feriePage = await ditJobnetPage.OpenFerie(device);
            await feriePage.OpretFerie();
            await feriePage.VisFerieOversigt();
            await feriePage.VisFeriedetaljer();
            await feriePage.SletFerie();
        }
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("KON-10350")]
    public async Task TestSorgorlovGiverFritagelserIVoSOgJobSearch()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetBorgerUdenFritagelser();
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            var status = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V3.GetPersonVisiteringOgStatusStatus());
            status.ReturnValue.Fritagelser.Count.Should().Be(0);

            CreateAbsenceRequestDto body = new CreateAbsenceRequestDto(DateTime.Today, Guid.NewGuid(), null, null, AbsenceTypeCodeList.Sorgorlov, DateTime.Today.AddDays(30), DateTime.Today);
            await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.CreateAbsence(body));

            await Task.Delay(TimeSpan.FromSeconds(5));

            status = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V3.GetPersonVisiteringOgStatusStatus());
            status.ReturnValue.Fritagelser.Count.Should().Be(5);

            var cvElementRulesInfo = await executor.InJobSearch().AsCitizen().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            cvElementRulesInfo.ReturnValue.CvElementRulesInfo.IsExemptFromCv.Should().BeTrue();
            cvElementRulesInfo.ReturnValue.CvElementRulesInfo.IsExemptFromCvAvailability.Should().BeTrue();
        }

        builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengemodtagerWithSorgorlov();
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            var status = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V3.GetPersonVisiteringOgStatusStatus());
            status.ReturnValue.Fritagelser.Count.Should().Be(5);
        }
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("KON-10351")]
    public async Task TestSorgorlovGiverFritagelserIJobsearch()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            CreateAbsenceRequestDto body = new CreateAbsenceRequestDto(DateTime.Today, Guid.NewGuid(), null, null, AbsenceTypeCodeList.Sorgorlov, DateTime.Today.AddDays(30), DateTime.Today);
            await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.CreateAbsence(body));

            await Task.Delay(TimeSpan.FromSeconds(5));

            var cv = await executor.InJobSearch().AsStar().Call(x => x.PersonJobSearchStatus.V2.GetPersonJobSearchStatus());
            cv.ReturnValue.CvElementRulesInfo.IsExemptFromCv.Should().BeTrue();
            cv.ReturnValue.CvElementRulesInfo.IsExemptFromCvAvailability.Should().BeTrue();
        }
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("KON-10520")]
    public async Task BorgerMelderSigRaskPaaJobnet()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetTilmeldtDagpengemodtager()
            .InVisiteringOgStatus(x => x.WithAbsence(AbsenceTypeCodeList.SygdomSygemelding, DateTime.Now.AddDays(-2)));

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password);

            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            await findJobForside.WaitForPageToLoad();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            MeldDigSygRaskPage meldDigSygRaskPage = await ditJobnetPage.OpenMeldDigSygRask();
            await Task.Delay(TimeSpan.FromSeconds(5));
            meldDigSygRaskPage = await meldDigSygRaskPage.ClickMeldDigRaskButton();
            await Task.Delay(TimeSpan.FromSeconds(5));
            meldDigSygRaskPage = await meldDigSygRaskPage.ClickGemOgFortsaetButton();
            await Task.Delay(TimeSpan.FromSeconds(5));
            meldDigSygRaskPage = await meldDigSygRaskPage.ClickBekraeftRaskmeldingButton();
            await Task.Delay(TimeSpan.FromSeconds(5));
            meldDigSygRaskPage = await meldDigSygRaskPage.ClickFortsaetButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            Assert.That(await findJobForside.DoesObjectWithTestIdExist("btn-logud"), Is.True);
            await loginPage.Menu.LogUd();

            //Slaa op i VisiteringOgStatus og se at sidste sygedag er sat til i går i Absence 11
            var absences = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            absences.ReturnValue.Absences.Count.Should().Be(1);
            var absence = absences.ReturnValue.Absences.ElementAt(0);
            absence.AbsenceType.Should().Be(AbsenceTypeCodeList.SygdomSygemelding);
            absence.EndDate.Should().Be(DateTime.Today.AddDays(-1));
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("KON-10519")]
    public async Task BorgerMelderSigSygPaaJobnet()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetTilmeldtDagpengemodtager();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            // En tilmeldt borger, der ikke er sygemeldt, har en tilmelding i VisiteringOgStatusStatus
            var borgerStatus = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V2.GetPersonVisiteringOgStatusStatus());
            var enrollment = borgerStatus.ReturnValue.Enrollment;
            enrollment.Should().NotBeNull();

            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password);

            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password));
            await findJobForside.WaitForPageToLoad();

            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            MeldDigSygRaskPage meldDigSygRaskPage = await ditJobnetPage.OpenMeldDigSygRask();
            await Task.Delay(TimeSpan.FromSeconds(5));

            //Meld-dig-syg-flow:
            meldDigSygRaskPage = await meldDigSygRaskPage.ClickMeldDigSygButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            meldDigSygRaskPage = await meldDigSygRaskPage.VaelgNejTilBeskaeftigelseButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            meldDigSygRaskPage = await meldDigSygRaskPage.ClickMeldDigSygGemOgFortsaetButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            meldDigSygRaskPage = await meldDigSygRaskPage.ClickMeldDigSygMeldDigSygButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            meldDigSygRaskPage = await meldDigSygRaskPage.ClickMeldDigSygAfslutButton();
            await Task.Delay(TimeSpan.FromSeconds(5));

            // Verificer at borger er logget ind ved at tjekke efter tekst på forsiden
            Assert.That(await findJobForside.DoesObjectWithTestIdExist("btn-logud"), Is.True);

            await loginPage.Menu.LogUd();

            //Slaa op i VisiteringOgStatus og se at foerste sygedag er sat til dags dato i Absence 11
            var absences = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            absences.ReturnValue.Absences.Count.Should().Be(1);
            var absence = absences.ReturnValue.Absences.ElementAt(0);
            absence.AbsenceType.Should().Be(AbsenceTypeCodeList.SygdomSygemelding);
            absence.StartDate.Should().Be(DateTime.Today);

            //Borger der er sygemeldt, skal ikke have en Enrollment i VisiteringOgStatusStatus
            borgerStatus = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V2.GetPersonVisiteringOgStatusStatus());
            enrollment = borgerStatus.ReturnValue.Enrollment;
            enrollment.Should().BeNull();
        }
    }

    public static class SearchOptionsTestCases
    {
        public static IEnumerable<TestCaseData> EnrollmentCases
        {
            get
            {
                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                ).SetName("TestJobnetTilmeldDagpengemodtager");

                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager()
                ).SetName("TestJobnetTilmeldKontanthjaelpsmodtager");
            }
        }

        public static IEnumerable<TestCaseData> YourTasksCases
        {
            get
            {
                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                ).SetName("TestJobnetDineOpgaverDagpengemodtagerFørsteGang");

                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager()
                ).SetName("TestJobnetDineOpgaverKontanthjælpsmodtager");
            }
        }

        public static IEnumerable<TestCaseData> Dev
        {
            get
            {
                yield return new TestCaseData("", NoDevice);
            }
        }

        public static IEnumerable<TestCaseData> Daily
        {
            get
            {
                // Desktop browsers
                yield return new TestCaseData(Chrome, DesktopChrome);
                yield return new TestCaseData(Firefox, DesktopFirefox);
                yield return new TestCaseData(Safari, DesktopSafari);
                yield return new TestCaseData(Edge, DesktopEdge);

                // Mobile devices
                yield return new TestCaseData(Safari, IPhone15);
                yield return new TestCaseData(Chrome, GalaxyS24);
            }
        }
    }

    private static async Task<string> GetOrCreateMitIdSimulatorLogin(TestExecutor executor, string password, string? browser = null, string? device = null)
    {
        MitIdSimulatorTestContext mitIdSimulatorContext = await executor.CreateMitIdSimulatorContext(browser, device);
        var homePage = await mitIdSimulatorContext.GotoHomePage();

        var searchResultPage = await homePage.SearchIdentity(executor.TestPerson.CivilRegistrationIdentifier);
        var results = await searchResultPage.GetSearchResults();

        if (results.Any())
        {
            return results.First();
        }
        else
        {
            var createIdentityPage = await homePage.GotoCreateIdentityPage();
            return await createIdentityPage.CreateIdentity(password);
        }
    }
}


