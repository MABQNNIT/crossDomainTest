using Star.CrossDomainTest.Infrastructure.Facades.Jobnet;
using Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;

namespace Star.CrossDomainTest.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class JobnetTest
{
    [Test]
    [Ignore("Work in progress")]
    public async Task TestJobnet()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create().Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            JobnetTestContext context = await executor.CreateJobnetContext();
            HomePage homePage = await context.GotoHomePage();
            DitJobnetPage ditJobnetPage = await homePage.Menu.OpenDitJobnet();
            JoblogPage joblogPage = await ditJobnetPage.Menu.OpenJoblog();
            FindJobPage findJobPage = await joblogPage.Menu.OpenFindJob();

            //HomePage homePage2 = await context.GotoHomePage();
            //await homePage2.ClickHello();
        }
    }
}