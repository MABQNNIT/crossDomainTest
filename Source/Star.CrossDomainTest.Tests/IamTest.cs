using Star.Foundation.EventCore;
using Star.Foundation.EventCore.EventReplay;

namespace Star.CrossDomainTest.Tests;

internal class IamTest
{
    [Test]
    public async Task TestLss()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager(environment)
            .WithCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            IEvent i = new DummyEvent()
            {
                Name = "Jensen"
            };

            var result = await executor.InEventBroker().PublishEvent(i);
            await result.WaitForAllEventsToComplete();
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .Build();
    }
}

public class DummyEvent : IEvent
{
    public IReplayStrategy GetReplayStrategy()
    {
        throw new NotImplementedException();
    }

    public string? Name
    {
        get;
        set;
    }
}
