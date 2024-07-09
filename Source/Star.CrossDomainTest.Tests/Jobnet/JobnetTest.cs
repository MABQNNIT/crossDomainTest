using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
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
            await homePage.AcceptCookies();
            FindJobPage findJobPage = await homePage.FindYourNewJobSearch("elektriker");
            Assert.IsNotNull(findJobPage);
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
            await dineCvOplysningerPage.GemObligatoriskeDele("Bager", "02/2024");
            //await dineCvOplysningerPage.RedigerObligatoriskeDele("Kok", "02/2022");
            //await dineCvOplysningerPage.SletObligatoriskeDele();
            await Task.Delay(5000);
        }
    }
}