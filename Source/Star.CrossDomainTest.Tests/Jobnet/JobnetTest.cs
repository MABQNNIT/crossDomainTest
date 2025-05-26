using System.Threading;
using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]

public class JobnetTest : TestBase
{

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task LoginToJobnetClassic()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Get browser context directly instead of using the page object pattern
            var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false // Set to false to see the browser window
            });

            // Create a new context without video recording
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true // Important for test environments
            });

            // Create a new page
            var page = await context.NewPageAsync();

            try
            {
                await page.GotoAsync("https://jobt12.jobnettest.dk");
                Console.WriteLine("Navigated to Jobnet Classic site");

                await Task.Delay(5000);
                await page.GetByRole(AriaRole.Link, new() { Name = "Har du ikke MitID? Gå til log" }).ClickAsync();

                await Task.Delay(5000);
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" }).ClickAsync();
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast brugernavn" }).FillAsync("IngerbethCorynne");

                await Task.Delay(2000);
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" }).ClickAsync();
                await page.GetByRole(AriaRole.Textbox, new() { Name = "Indtast adgangskode" }).FillAsync("o7lsijwq");

                await Task.Delay(2000);
                await page.GetByRole(AriaRole.Button, new() { Name = "Log ind" }).ClickAsync(new LocatorClickOptions
                {
                    Timeout = 30000 // 30 seconds instead of default
                });

                await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
                {
                    Timeout = 60000 // 60 seconds
                });

                await Task.Delay(2000);
                await page.GotoAsync("https://jobt12.jobnettest.dk/CV/Citizen/MyPage");

                try
                {
                    await page.GetByRole(AriaRole.Button, new() { Name = "Luk vindue" }).ClickAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No popup window appeared or failed to close it: {ex.Message}");
                }

                bool isLoggedIn = await page.GetByRole(AriaRole.Link, new() { Name = "Log ud" }).IsVisibleAsync();

                Assert.That(isLoggedIn, Is.True, "Failed to log in to Jobnet Classic");

                Console.WriteLine("Successfully logged in to Jobnet Classic");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);

                throw;
            }
            finally
            {
                // Clean up resources
                await page.CloseAsync();
                await context.CloseAsync();
                await browser.CloseAsync();
            }
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetLogIndOgLogUd()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
            await loginPage.Menu.LogUd();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("JOBS-6465")]
    public async Task TestJobnetCvOplysninger()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DineCvOplysningerPage dineCvOplysningerPage = await ditJobnetPage.OpenDineCvOplysninger();
            await dineCvOplysningerPage.OpretObligatoriskeDele();
            await dineCvOplysningerPage.TjekKontaktinformationStatus();
            await dineCvOplysningerPage.RedigerObligatoriskeDele();
            await dineCvOplysningerPage.TjekArbejdserfaringStatus();
            await dineCvOplysningerPage.TjekUddannelseStatus();
            await dineCvOplysningerPage.TjekCvStatus();
            await dineCvOplysningerPage.SletObligatoriskeDele();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetJoblog()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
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
            await joblog.UpdaterStatusJoblogKort();
            await joblog.SletJobblog();

        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetJoblogAndenAktivitet()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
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
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.TilfoejRedigerSletJegSoegerJobSom();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("jobs-6525")]
    public async Task TestDitJobmatchAnsaettelsesbetingelser()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginPage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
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
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginpage.LogInAs(TestUsers.Tore);
            await findJobForside.AcceptCookies();
            await findJobForside.SoegningFindJob();
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    //[Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobUdenLogind()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            await loginpage.AcceptCookies();
            FindJobUdenLogindPage findJobUdenLogind = await loginpage.OpenFindJobUdenLogind();
            await findJobUdenLogind.SoegningFindJobUdenLogInd();
            Thread.Sleep(3000);
        }
    }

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
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            FindJobPage findJobForside = await loginpage.LogInAs(TestUsers.Tore); //Testbruger med straksbooking skal oprettes som testdata
            await loginpage.AcceptCookies();
            DitJobnetPage ditJobnetPage = await findJobForside.Menu.OpenDitJobnet();
            DineOpgaverPage dineOpgaverPage = await ditJobnetPage.OpenDineOpgaver();            
            await dineOpgaverPage.GennemfoerOgTjekOpgavekortStraksbooking();

            
        }
    }
}
