using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.JobSearch;

public class JobSearchSmokeTest : TestBase
{
    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    public async Task JobSearchSimpleTest()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var result = await executor.InJobSearch().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
        }
    }


    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    [Ignore("TODO: Fix senere")]
    public async Task JobSearch_ExecuteBatchJob_AssertBatchLogServiceIsCalledTwice()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().RunBatchJob(x => x.GdprDeleteCv);

            await executor.InCustomMockServer(executor.Environment.Dfdg!).Verify(apiResponse => apiResponse.Requests.Count.Should().Be(2));
        }
    }

    [Test, Owner(Team.Jobsoegning)]
    [JiraIssue("TODO")]
    public async Task CallFritekstsoegningInJobSearch_TriggersCallsToAnkiroAndDawa()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithMockServerDawa(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroManagement(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroSearch(scriptSubFolder: "Simple1")
            .WithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().AsStar().Call(x => x.CvSoege.V1.Fritekstsoegning());
            await executor.InCustomMockServer(executor.Environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(executor.Environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
        }
    }
}