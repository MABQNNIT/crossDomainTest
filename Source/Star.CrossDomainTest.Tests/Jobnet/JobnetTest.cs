using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
[Owner(Team.Jobsoegning)]
public class JobnetTest : TestBase
{
    [Test, Ignore("Not running")]
    //[Test]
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

    [Test, Ignore("Not running")]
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

    //[Test, Ignore("Playwright issues")]
    [Test]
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

    [Test, Ignore("Not running")]
    //[Test]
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

    [Test, Ignore("Not running")]
    //[Test]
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

    //[Test, Ignore("Not running")]
    [Test]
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
    /*var v = await executor.InJobSearch().AsJobCenter("10100").Call(x => x.Cv.V2.GetCvAsPdf());
    var pdf = v.ReturnValue.CvAsPdf.PdfData;
    var v2 = await executor.InBorgerindsats().AsUnemploymentFund().Call(x => x.MinPlan.V1.GetMinPlan(Guid.Empty));
    //v2.ReturnValue.MinPlanVersion.PlanVersionHaendelsestyper.*/
}