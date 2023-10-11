using Star.EksternKommunikation.Events.Security.V1;
using Star.Foundation.EventCore;
using Star.Foundation.EventCore.EventReplay;
using Star.Foundation.Framework.CodeListEnums;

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
            var @event = new BrugerOpdateretEvent
            {
                Active = true,
                ClientSystemTypeId = 1,
                Displayname = "Test",
                IsOrganisationCertificate = true,
                Key = "Test",
                Organisations = new List<Organisation>
                {
                    new Organisation { Code = "10100", Type = (int)OrganisationTypeCodeList.JobCenter }
                }
            };

            var result = await executor.InEventBroker().PublishEvent(@event);
            await result.WaitForAllEventsToComplete();


        }
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithEksternkommunikationDb()
            .WithEksternkommunikationEventReceiver(StarApplication.DFDG)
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
