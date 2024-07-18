using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using NUnit.Framework.Internal;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Jobnet;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest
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
            HomePage homePage = await context.GotoHomePage();
            //await homePage.AcceptCookies();
            FindJobPage findJobPage = await homePage.FindYourNewJobSearch("elektriker");
            Assert.IsNotNull(findJobPage);
            await Task.Delay(3000);
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetCvOplysninger()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            FindJobLoggedIn findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
            DineCvOplysningerPage dineCvOplysningerPage = await ditJobnetPage.OpenDineCvOplysninger();
            await dineCvOplysningerPage.GemObligatoriskeDele("Bager", "02/2024"); //todo: "uddannelse", "slutdato");
            //await dineCvOplysningerPage.RedigerObligatoriskeDele("Kok", "02/2022", "uddannelse", "slutdato");
            //await dineCvOplysningerPage.SletObligatoriskeDele();
            await Task.Delay(5000);
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task TestDitJobmatchJSJS()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            FindJobLoggedIn findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.JegSoegerJobSom("Maskinmester", "03/2023");
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task TestDitJobmatchAnsaettelsesbetingelser()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            FindJobLoggedIn findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
            DitJobmatchPage ditJobmatchPage = await ditJobnetPage.OpenDitJobmatch();
            await ditJobmatchPage.Ansaettelsesbetingelser();
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetLogInd()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            FindJobLoggedIn findJobLoggedInPage = await homePage.LogIn("");
            DitJobnetPage ditJobnetPage = await findJobLoggedInPage.OpenDitJobnet();
        }
    }
}