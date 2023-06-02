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
            //.WithMockServerAmportal("Simple1")
            //.WithMockServerDawa("Simple1")
            .WithMockServerDfdg("Simple1")
            //.WithLss()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.Empty();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }

    [Test]
    public async Task TestLssForSit()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            //.WithMockServerAmportal("Simple1")
            //.WithMockServerSsoService("Simple1")
            .WithLssForSit()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.Empty();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }
}