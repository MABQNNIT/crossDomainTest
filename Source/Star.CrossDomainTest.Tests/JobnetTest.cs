using Star.CrossDomainTest.Infrastructure.Facades.Jobnet;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;

namespace Star.CrossDomainTest.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest
{
    [Test]
    [Ignore("WIP")]
    public async Task TestJobnet()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create().Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            await homePage.AcceptCookies();
            FindJobPage findJobPage = await homePage.FindYourNewJobSearch("elektriker");
        }
    }

    [Test]
    [Ignore("WIP")]
    public async Task TestJobnetThroughContainers()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithJobnet()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }
}