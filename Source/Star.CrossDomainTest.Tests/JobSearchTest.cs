using FluentAssertions;

namespace Star.CrossDomainTest.Tests;

public class JobSearchTest
{
    [Test]
    public async Task CallFritekstsoegningInJobSearch_TriggersCallsToAnkiroAndDawa()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDawa(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroManagement(scriptSubFolder: "Simple1")
            .WithMockServerAnkiroSearch(scriptSubFolder: "Simple1")
            .WithProfileData()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment)
            .WithCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InJobSearch().AsStar().Call(x => x.CvSoege.V1.Fritekstsoegning());
            await executor.InCustomMockServer(environment.Dawa!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
        }
    }
}