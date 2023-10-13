using FluentAssertions;

namespace Star.CrossDomainTest.Tests;

public class JobSearchTest
{
    [Test]
    public async Task CallFritekstsoegningInJobSearch_TriggersCallsToAnkiroAndDawa()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDawa("Simple1")
            .WithMockServerAnkiroManagement("Simple1")
            .WithMockServerAnkiroSearch("Simple1")
            .WithProfileData()
            .WithJobSearchDb()
            .WithRabbitMq()
            .WithJobSearchWebApi()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment)
            .WithCv(x => x.WithEverydayLifeInfo().WithJobTarget());

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InJobSearch().AsStar().Call(x => x.CvSoege.V1.Fritekstsoegning());
            await executor.InCustomMockServer(environment.Dawa!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            await executor.InCustomMockServer(environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
        }
    }
}