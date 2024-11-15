using Star.CrossDomainTest.Infrastructure.Attributes;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest : TestBase
{
    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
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
            FindJobPage findJobPage = await loginpage.FindYourNewJob();
        }
    }

    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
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
            LogIndsidePage loginPage = await context.GotoLoginSide();
            //LogIndsidePage findJobLoggedInPage = await loginPage.LogInAs();
        }
    }

    [Test, Ignore("Playwright issues")]
    //[Test, Owner(Team.Jobsoegning)]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
            DineCvOplysningerPage dineCvOplysningerPage = await ditJobnetPage.OpenDineCvOplysninger();
            await dineCvOplysningerPage.GemObligatoriskeDele();
            await dineCvOplysningerPage.RedigerObligatoriskeDele();
            await dineCvOplysningerPage.TjekKontaktinformationStatus();
            await dineCvOplysningerPage.TjekArbejdserfaringStatus();
            await dineCvOplysningerPage.TjekUddannelseStatus();
            await dineCvOplysningerPage.TjekCvStatus();
            await dineCvOplysningerPage.SletObligatoriskeDele();
        }
    }

    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.JegSoegerJobSom();
        }
    }

    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
    [Test, Owner(Team.Jobsoegning), Ignore("Not running")]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.Ansaettelsesbetingelser();
        }
    }

    [Test, Ignore("Not running")]
    //[Test, Owner(Team.Jobsoegning)]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            await loginPage.Menu.LogUd();
        }
    }

    [Test, Ignore("Not running")]
    //[Test]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            JoblogPage joblog = await findJobForsidePage.Menu.OpenJoblog();
            string stilling = "bager " + Guid.NewGuid();
            await joblog.OpretJoblog(stilling);
            await JoblogHelper.VerifyCreatedJoblog(executor, stilling);
            await joblog.RedigerJoblog();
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            JoblogPage joblog = await findJobForsidePage.Menu.OpenJoblog();
            await joblog.OpretAndenAktivitet();
            await joblog.RedigerAndenAktivitet();
            await joblog.SletAndenAktivitet();
        }
    }
}
