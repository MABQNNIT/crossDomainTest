using Star.CrossDomainTest.Infrastructure.Facades.Jobnet;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest
{
    [Test]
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
            Assert.IsNotNull(findJobPage);
        }
    }
}