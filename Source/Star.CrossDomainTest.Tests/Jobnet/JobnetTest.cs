using Star.CrossDomainTest.Infrastructure.Attributes;
using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;
using FirebirdSql.Data.Services;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;
using Elasticsearch.Net.Specification.WatcherApi;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]

public class JobnetTest : TestBase
{
    //[Test, Ignore("Not running")]
    [Test, Owner(Team.Jobsoegning)]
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
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            await loginPage.Menu.LogUd();
        }
    }

    //[Test, Ignore("Playwright issues")]
    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("JOBS-6465")]
    public async Task TestJobnetCvOplysninger()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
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

    //[Test, Ignore("Not running")]
    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetJoblog()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginPage = await context.GotoLoginSide();
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            JoblogPage joblog = await findJobForsidePage.Menu.OpenJoblog();
            DitJobnetPage ditJobnetPage = await joblog.Menu.OpenDitJobnet();
            //string stilling = "bager " + Guid.NewGuid();
            await joblog.OpretJoblogObligatoriskeFelterOgFiler(/*stilling*/);
            ////this check doesn't work as long as jobnet is executed from a non-local environment
            //await JoblogHelper.VerifyCreatedJoblog(executor, stilling);
            //await joblog.Rejsetidsberegner();
            //executor.InJobSearch().AsStar().Call(x=> x.Rejseplan.V1.RejsetidMellemGeolokationer())
            await joblog.RedigerJoblogObligatoriskeFelter();
            await joblog.UpdaterStatusJoblogKort();
            KalenderOgMoederPage kalenderOgMoeder = await ditJobnetPage.OpenKalenderOgMoeder();
            await joblog.SletJobblog();
        }
    }

    [Test, Ignore("Not running")]
    //[Test]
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
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            JoblogPage joblog = await findJobForsidePage.Menu.OpenJoblog();
            await joblog.OpretAndenAktivitetObligatoriskeFelter();
            await joblog.RedigerAndenAktivitetObligatoriskeFelter();
            await joblog.SletAndenAktivitet();
        }
    }

    //Dit jobmatch
    [Test, Owner(Team.Jobsoegning)] //Ignore("Not running")]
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
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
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
            FindJobUdenLogindPage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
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

    //FIND JOB
    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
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
            //await homePage.AcceptCookies();
            FindJobUdenLogindPage findJobForsidePage = await loginpage.LogInAs(TestUsers.Tore);
        }
    }

    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJobForside()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoLoginSide();
            FindJobUdenLogindPage findJobForsidePage = await loginpage.OpenFindJob();
            await findJobForsidePage.SoegningFindJob();
        }
    }
}
