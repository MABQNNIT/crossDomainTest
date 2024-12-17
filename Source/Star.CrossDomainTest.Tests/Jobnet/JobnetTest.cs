using Star.CrossDomainTest.Infrastructure.Attributes;
using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.CodeLists;
using FirebirdSql.Data.Services;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]

//login-logout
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            await loginPage.Menu.LogUd();
        }
    }

    //CV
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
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

    //JOBLOG
    //[Test, Ignore("Not running")]
    [Test, Owner(Team.Jobsoegning)]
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
            DitJobnetPage ditJobnetPage = await joblog.Menu.OpenDitJobnet();
            KalenderOgMoederPage kalenderOgMoeder = await ditJobnetPage.OpenKalenderOgMoeder();            
        }
    }


    ////string stilling = "bager " + Guid.NewGuid();
    //await joblog.OpretJoblogObligatoriskeFelterOgFiler(/*stilling*/);
    ////this check doesn't work as long as jobnet is executed from a non-local environment
    ////TODO: await JoblogHelper.VerifyCreatedJoblog(executor, stilling);
    ////await joblog.Rejsetidsberegner();
    ////executor.InJobSearch().AsStar().Call(x=> x.Rejseplan.V1.RejsetidMellemGeolokationer())
    //await joblog.RedigerJoblogObligatoriskeFelter();
    //await joblog.UpdaterStatusJoblogKort();
    //DitJobnetPage ditJobnetPage = await joblog.Menu.OpenDitJobnet();
    //KalenderOgMoederPage kalenderOgMoeder = await ditJobnetPage.OpenKalenderOgMoeder();

    //await joblog.SletJobblog();

    [Test, Ignore("Not running"), Owner(Team.Jobsoegning)]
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
            FindJobForsidePage findJobForsidePage = await loginPage.LogInAs(TestUsers.Tore);
            DitJobnetPage ditJobnetPage = await findJobForsidePage.Menu.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.JegSoegerJobSom();
        }
    }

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
            await TjekSynligeAnsaettelsesbetingelser(ditJobmatchPage);
            await ditJobmatchPage.Ansaettelsesbetingelser();
        }
    }

    private static async Task TjekSynligeAnsaettelsesbetingelser(DitJobmatchPage ditJobmatchPage)
    {
        JobConditionTypeCodeList[] groupWeeklyWorkingHours =
        {
                JobConditionTypeCodeList.Fuldtid,
                JobConditionTypeCodeList.Deltid,
            };
        JobConditionTypeCodeList[] groupEmploymentStart =
        {
                JobConditionTypeCodeList.HurtigstMuligt,
                JobConditionTypeCodeList.EfterAftale,
            };
        JobConditionTypeCodeList[] groupEmploymentType =
        {
                JobConditionTypeCodeList.FastJob,
                JobConditionTypeCodeList.MidlertidigtJob,
            };
        JobConditionTypeCodeList[] groupEmploymentConditions =
        {
                JobConditionTypeCodeList.AlmindeligeVilkaar,
                JobConditionTypeCodeList.Efterloen,
                JobConditionTypeCodeList.FoertidspensionPaaSaerligeVilkaar
            };
        await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(groupWeeklyWorkingHours);
        await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(groupEmploymentStart);
        await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(groupEmploymentType);
        await ditJobmatchPage.TjekSynligeAnsættelsesbetingelser(groupEmploymentConditions);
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
            FindJobPage findJobPage = await loginpage.FindYourNewJob();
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
            LogIndsidePage loginPage = await context.GotoLoginSide();
        }
    }
}
