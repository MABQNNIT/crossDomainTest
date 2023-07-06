using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests;

public class LssTest
{
    [Test]
    public async Task TestLss()
    {
	    IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithStagingDwh()
            .WithMockServerDfdg("Simple1")
            .WithMockServerJobnet("Simple1")
            .WithMockServerLegacy("Simple1")
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithBorgerkommunikationDb()
            .WithBorgerkommunikationWebApi()
            .WithVisiteringOgStatusDb()
            .WithVisiteringOgStatusWebApi()
            .WithKontaktforloebDb()
            .WithKontaktforloebWebApi()
            .WithLss()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }

    [Test, Ignore("This is only a temp setup test")]
    public async Task TestLssForSit()
    {
	    IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            //.WithMockServerAmportal("Simple1")
            //.WithMockServerSsoService("Simple1")
            .WithLssForSit()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }
}