using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests;

public class JobSearchTest
{
    [Test]
    public async Task JobSearch_ExecuteBatchJob_AssertBatchLogServiceIsCalledTwice()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithProfileData()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithJobSearchBatchJobRunner();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().RunBatchJob(x => x.GdprDeleteCv);

            await executor.InCustomMockServer(executor.Environment.Dfdg!).Verify(apiResponse => apiResponse.Requests.Count.Should().Be(2));
        }
    }

    [Test]
    public async Task CallFritekstsoegningInJobSearch_TriggersCallsToAnkiroAndDawa()
    {
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDawa(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroManagement(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroSearch(scriptSubFolder: "Simple1")
            .WithProfileData()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().AsStar().Call(x => x.CvSoege.V1.Fritekstsoegning());
            await executor.InCustomMockServer(executor.Environment.Dawa!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(executor.Environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(executor.Environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
        }
    }
}