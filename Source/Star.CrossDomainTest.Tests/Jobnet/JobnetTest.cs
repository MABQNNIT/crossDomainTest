using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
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
    [Ignore("Kan ikke køre i pipeline endnu")]
    public async Task TestJobnet()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create().WithJobnet();
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            await homePage.AcceptCookies();
            FindJobPage findJobPage = await homePage.FindYourNewJobSearch("elektriker");
            Assert.That(findJobPage, Is.Not.Null);
        }
    }
}