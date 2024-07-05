using Docker.DotNet.Models;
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
    public async Task TestJobnet()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            await homePage.AcceptCookies();
            FindJobPage findJobPage = await homePage.FindYourNewJobSearch("elektriker");
            Assert.IsNotNull(findJobPage);
        }
    }
    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetLogin()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            await homePage.LogIn("insert cpr");
            DitJobnetPage ditJobnetPage = await homePage.OpenDitJobnet();
            await Task.Delay(5000);
        }
    }
    [Test]
    [JiraIssue("TODO")]
    public async Task TestJobnetCvArbejdserfaring()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
        //.WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            await homePage.LogIn("insert cpr");
            DitJobnetPage ditJobnetPage = await homePage.OpenDitJobnet();
            DineCvOplysningerPage dineCvOplysningPage = await ditJobnetPage.OpenDineCvOplysninger();
            await dineCvOplysningPage.GemObligatoriskeDele("Bager", "01/2023");
            await dineCvOplysningPage.RedigerObligatoriskeDele("Kok", "02/2022");
            await dineCvOplysningPage.SletObligatoriskeDele();
            await Task.Delay(5000);
        }
    }
}