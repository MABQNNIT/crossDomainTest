using Microsoft.Extensions.Configuration;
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


namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest"), Category("Jobnet")]

public class JobnetTest : TestBase
{
    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithUserNameAndPasswordWithSyntheticPerson()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager();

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
    [Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithSyntheticPerson()
    {
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager();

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
    [Category("Miljoesikring")]
    public async Task TestJobnetLogIndOgLogUdWithFixedPerson()
    {
        foreach (var v in ConfigurationHelper.GetStarConfigurationRoot().AsEnumerable())
        {
            Console.WriteLine(v.Key + ": " + v.Value);
        }

        var cprs = CrossDomainConfigurationExtensions.GetTestCprNumbers();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.FromExistingPerson(cprs.First());

        await using (TestExecutor executor = await TestExecutor.CreateForMiljoesikring(builder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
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
    public async Task TestJobnetCvOplysninger()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DineCvOplysningerPage dineCvOplysningerPage = await ditJobnetPage.OpenDineCvOplysninger();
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
    public async Task TestJobnetJoblog()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            SearchOptions options = SearchOptionsBuilder.Create().AsDagpengeModtager().WithEnrollmentValue("1").Build();
            var testMitIDUsername = await searchPage.GetRandomTestMitID(options);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(testUser);
            JoblogPage joblog = await findJobForside.Menu.OpenJoblog();
            //string stilling = "bager " + Guid.NewGuid();
            await joblog.OpretJoblogObligatoriskeFelterOgFiler(/*stilling*/);
            ////this check doesn't work as long as jobnet is executed from a non-local environment
            //await JoblogHelper.VerifyCreatedJoblog(executor, stilling);
            //await joblog.Rejsetidsberegner();
            //executor.InJobSearch().AsStar().Call(x=> x.Rejseplan.V1.RejsetidMellemGeolokationer())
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
    public async Task TestJobnetJoblogAndenAktivitet()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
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
    public async Task TestDitJobmatchJSJS()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.SletAlleJsjs();
            await ditJobmatchPage.TilfoejRedigerSletJegSoegerJobSom();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("jobs-6525")]
    public async Task TestDitJobmatchAnsaettelsesbetingelser()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);

            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            IEnumerable<JobConditionTypeCodeList[]> combinations = DitJobmatchHelper.GetValidCombinations();
            await Task.Delay(TimeSpan.FromSeconds(3));
            foreach (JobConditionTypeCodeList[] combination in combinations)
            {
                await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(combination);
            }
            await ditJobmatchPage.RedigerAnsaettelsesbetingelser();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJob()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobPage findJobForside = await loginpage.LogInAs(TestUsers.Tore);
            await findJobForside.SoegningFindJob();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobUdenLogind()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.SoegningFindJobUdenLogInd();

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
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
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
    public async Task TestJobnetFilterAnsaettelsesVarighed()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.FilterAnsaettelsesVarighedFindJobUdenLogInd();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterFagområde()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.FilterFagområdeFindJobUdenLogInd();

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterGeographicLocation()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.FilterGeografiskInddelingFindJobUdenLogInd();

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterArbejdstidTimeangivelse()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.FilterArbejdstidTimeangivelseFindJobUdenLogInd();

        }
    }
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFilterAnsaettelsesVilkaar()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.FilterAnsaettelsesVilkårFindJobUdenLogInd();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobSortering()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.SorteringFindJobUdenLogInd();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobSøgningMarkeringMedFed()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.SøgningMarkeretMedFedFindJobUdenLogInd();

        }
    }


    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetGemJob()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            SearchOptions options = SearchOptionsBuilder.Create().AsDagpengeModtager().WithEnrollmentValue("1").Build();
            var testMitIDUsername = await searchPage.GetRandomTestMitID(options);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(testUser);
            var gemtJobId = await findJobForside.OpretGemtJob();
            Console.WriteLine(gemtJobId);
            GemteJobsPage gemteJobsSide = await findJobForside.Menu.OpenGemteJob();
            await gemteJobsSide.VerificerGemtJob(gemtJobId);


        }

    }
    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    [TestCaseSource(typeof(SearchOptionsTestCases), nameof(SearchOptionsTestCases.EnrollmentCases))]
    public async Task TestJobnetTilmeld(SearchOptions testCase)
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

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");*/

            JobnetTestContext jobnetContext = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await jobnetContext.GotoLoginSide();
            await loginPage.AcceptCookies();
            //FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);            
            HjaelpOgSupportPage hjaelpOgSupport = await loginPage.OpenHjaelpOgSupport();
            await hjaelpOgSupport.OpretSupportSagForBorger();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    [TestCaseSource(typeof(SearchOptionsTestCases), nameof(SearchOptionsTestCases.YourTasksCases))]
    public async Task TestJobnetDineOpgaver(SearchOptions testCase)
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
            DineOpgaverPage dineOpgaver = await ditJobnetPage.OpenDineOpgaver();
            await dineOpgaver.FindOpgaver();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6524")]
    public async Task TestFerie()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty();
        //.WithJobnet();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            LssTestContext lssContext = await executor.CreateLssContext();
            FrontPage frontPage = await lssContext.GotoFrontPage();

            AdvancedPersonSearchPage searchPage = await frontPage.GotoAdvancedPersonSearchPage();
            SearchOptions options = SearchOptionsBuilder.Create().AsDagpengeModtager().WithEnrollmentValue("1").Build();
            var testMitIDUsername = await searchPage.GetRandomTestMitID(options);

            TestUser testUser = new TestUser(testMitIDUsername, "Test1234");

            JobnetTestContext context = await executor.CreateExternalJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            await loginPage.AcceptCookies();
            FindJobPage findJobForside = await loginPage.LogInAs(testUser);
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            FeriePage feriePage = await ditJobnetPage.OpenFerie();
            await feriePage.OpretFerie();
            await feriePage.VisFerieOversigt();
            await feriePage.VisFeriedetaljer();
            await feriePage.SletFerie();
        }
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("KON-8637")]
    public async Task TestRaskmelding()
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
                    SearchOptionsBuilder.Create().IngenKontaktgruppe()
                        .WithEnrollmentValue("0")
                        .WithInsuredValue("1")
                        //.WithHasJobnetAccount("0")
                        .WithHasNoContactGroupIndex("0")
                        //.WithHasIntegrationContract("0")
                        .WithHasUnemploymentCounters("0")
                        .WithHasNoAbsence("1")
                        .WithBirthdateFrom("06-05-1990")
                        .WithBirthdateTo("06-05-1995")
                        .Build()
                ).SetName("TestJobnetTilmeldDagpengemodtager");

                yield return new TestCaseData(
                    SearchOptionsBuilder.Create().IngenKontaktgruppe()
                        .WithEnrollmentValue("0")
                        .WithInsuredValue("0")
                        //.WithHasJobnetAccount("0")
                        .WithHasNoContactGroupIndex("0")
                        //.WithHasIntegrationContract("0")
                        .WithHasNoContactGroupIndex("2")
                        .WithHasUnemploymentCounters("0")
                        .WithHasNoAbsence("1")
                        .WithBirthdateFrom("06-05-1990")
                        .WithBirthdateTo("06-05-1995")
                        .Build()
                ).SetName("TestJobnetTilmeldKontanthjælpsmodtager");
            }
        }

        public static IEnumerable<TestCaseData> YourTasksCases
        {
            get
            {
                yield return new TestCaseData(
                    SearchOptionsBuilder.Create().IngenKontaktgruppe()
                        .WithEnrollmentValue("0")
                        .WithInsuredValue("1")
                        //.WithHasJobnetAccount("0")
                        .WithHasNoContactGroupIndex("0")
                        //.WithHasIntegrationContract("0")
                        .WithHasUnemploymentCounters("0")
                        .WithHasNoAbsence("1")
                        //.WithBirthdateFrom("06-05-2003")
                        //.WithBirthdateTo("06-05-2005")                        
                        .Build()
                ).SetName("TestJobnetDineOpgaverDagpengemodtagerFørsteGang");

                yield return new TestCaseData(
                    SearchOptionsBuilder.Create().IngenKontaktgruppe()
                        .WithEnrollmentValue("0")
                        .WithInsuredValue("0")
                        //.WithHasJobnetAccount("0")
                        .WithHasNoContactGroupIndex("0")
                        //.WithHasIntegrationContract("0")
                        .WithHasUnemploymentCounters("0")
                        .WithHasNoAbsence("1")
                        //.WithBirthdateFrom("06-05-2003")
                        //.WithBirthdateTo("06-05-2005")                        
                        .Build()
                ).SetName("TestJobnetDineOpgaverKontanthjælpsmodtager");
            }
        }
    }

    private static async Task<string> GetOrCreateMitIdSimulatorLogin(TestExecutor executor, string password)
    {
        MitIdSimulatorTestContext mitIdSimulatorContext = await executor.CreateMitIdSimulatorContext();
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


