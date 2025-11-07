using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework.Internal;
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
using Star.Foundation.Framework.Configuration;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;
using static Star.CrossDomainTest.Infrastructure.Browsers;
using static Star.CrossDomainTest.Tests.Devices;



namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest"), Category("Jobnet")]
public class JobnetTest : TestBase
{
    public static string RunType = CrossDomainConfigurationExtensions.GetRunType();

    public static IEnumerable<TestCaseData> CurrentRunType
    {
        get
        {
            return RunType switch
            {
                "Daily" => SearchOptionsTestCases.Daily,
                "Dev" => SearchOptionsTestCases.Dev,
                _ => Enumerable.Empty<TestCaseData>()
            };
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetLogIndOgLogUdWithUserNameAndPasswordWithSyntheticPerson(string? browser = null, string? device = null)
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            var userNameAndPassword = await executor.InKomposit().AsStar().Call(x => x.UsernamePassword.V1.CreateUsernamePassword());

            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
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
    [Category("Miljoesikring")]
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetLogIndOgLogUdWithSyntheticPerson(string? browser = null, string? device = null)
    {
        
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("0907076940");
        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);

            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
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
    [Category("Miljoesikring")]
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetLogIndOgLogUdWithFixedPerson(string? browser = null, string? device = null)
    {
        foreach (var v in ConfigurationHelper.GetStarConfigurationRoot().AsEnumerable())
        {
            Console.WriteLine(v.Key + ": " + v.Value);
        }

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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetCvOplysninger(string? browser = null, string? device = null)
    {
        //IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            const string password = "Test1234";
            string userName = await GetOrCreateMitIdSimulatorLogin(executor, password, browser, device);
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(new TestUser(userName, password), browser, device);
            //tilføj kontaktoplysninger
            ProfilKontaktoplysningerPage profilKontaktoplysningertPage = await findJobForside.Menu.OpenProfilPage( browser, device);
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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetJoblog(string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetJoblogAndenAktivitet(string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            JoblogPage joblog = await findJobForside.Menu.OpenJoblog();
            await joblog.OpretAndenAktivitetObligatoriskeFelter();
            await joblog.RedigerAndenAktivitetObligatoriskeFelter();
            await joblog.SletAndenAktivitet();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6524")]
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestDitJobmatchJSJS(string? browser = null, string? device = null)
    {
        //IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestDitJobmatchAnsaettelsesbetingelser(string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetFindJob(string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
   [TestCaseSource(nameof(CurrentRunType))]
    public async Task TestJobnetFindJobUdenLogind(string? browser = null, string? device = null)
    {       
       
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext(browser, device);
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind("Tømrer", device);
            await findJobUdenLogind.SoegningFindJobUdenLogInd("Tømrer","Odense", device);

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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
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
   [TestCaseSource(nameof(CurrentRunType))]
    [JiraIssue("TODO")]
    public async Task TestJobnetGemJob(string? browser = null, string? device = null)
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
    /*
    [Test, Owner(Team.Jobsoegning)]
    [Ignore("Not running")]
    [JiraIssue("TODO")]
    /////////// Skal refaktoreres hvis den skal bruges ///////////
    public async Task TestJobnetHjaelpOgSupportForBorgere()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();        
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            //usikker på om det er nødvendigt med data driven login
            /*
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            SearchOptions options = SearchOptionsBuilder.Create().AsDagpengeModtager().Build();
            var testMitIDUsername = await searchPage.GetRandomTestMitID(options);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            //FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);            
            HjaelpOgSupportPage hjaelpOgSupport = await loginPage.OpenHjaelpOgSupport();
            await hjaelpOgSupport.OpretSupportSagForBorger();
        }
    }*/

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    [TestCaseSource(typeof(SearchOptionsTestCases), nameof(SearchOptionsTestCases.YourTasksCases))]
    public async Task TestJobnetDineOpgaver(ICrossDomainTestPersonBuilder testCase, string? browser = null, string? device = null)
    {
        //IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = testCase;
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
   [TestCaseSource(nameof(CurrentRunType))]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6524")]
    public async Task TestFerie(string? browser = null, string? device = null)
    {
        //IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();
        //ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson("");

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
    [JiraIssue("KON-8637")]
    public async Task TestRaskmelding(string? browser = null, string? device = null)
    {
        var builder = CrossDomainTestPersonBuilder.DataCatalog
            .GetDagpengeModtager()
            .InVisiteringOgStatus(x => x.WithAbsence(AbsenceTypeCodeList.SygdomSygemelding, DateTime.Now.AddDays(-1)));

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            //  Find person, der er Dagpengemodtager og sygemeldt (har fravaer 11)
            //  Af hensyn til time-out, henter vi kun eet soegeresultat

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            var testMitIDUsername = await searchPage.GetRandomTestMitIDForTestPersonBuilder(executor.TestPerson.CivilRegistrationIdentifier);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(testUser);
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

        public static IEnumerable<TestCaseData> Browsers
        {
            get
            {
                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                ).SetName("TestJobnetDineOpgaverDagpengemodtagerFoersteGang");

                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager()
                ).SetName("TestJobnetDineOpgaverKontanthjaelpsmodtager");
            }
        }

        public static IEnumerable<TestCaseData> Devices
        {
            get
            {
                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                ).SetName("TestJobnetDineOpgaverDagpengemodtagerFoersteGang");

                yield return new TestCaseData(
                    CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager()
                ).SetName("TestJobnetDineOpgaverKontanthjaelpsmodtager");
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


