using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest : TestBase
{
    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetFindJob() 
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoHomePage();
            //await homePage.AcceptCookies();
            FindJobPage findJobPage = await loginpage.FindYourNewJobSearch();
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
            LogIndsidePage homePage = await context.GotoHomePage();
            FindJobForsidePage findJobLoggedInPage = await homePage.LogIn("");
        }
    }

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
            LogIndsidePage loginPage = await context.GotoHomePage();
            FindJobForsidePage findJobLoggedInPage = await loginPage.LogIn("0101962067");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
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
    [JiraIssue("TODO")]
    public async Task TestDitJobmatchJSJS()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage loginpage = await context.GotoHomePage();
            FindJobForsidePage findJobLoggedInPage = await loginpage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.JegSoegerJobSom();
        }
    }

    [Test, Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestDitJobmatchAnsaettelsesbetingelser()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage homePage = await context.GotoHomePage();
            FindJobForsidePage findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.Ansaettelsesbetingelser();
        }
    }

    [Test, Ignore("Not running")]
    [JiraIssue("TODO")]
    public async Task TestJobnetLogInd()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            LogIndsidePage homePage = await context.GotoHomePage();
            FindJobForsidePage findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
        }
    }
}