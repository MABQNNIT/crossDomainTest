using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.EksternKommunikation.Events.Security.V1;
using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Tests;

internal class IamTest
{
    [Test]
    public async Task TestIam()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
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
                    new Organisation
                    {
                        Code = "10100",
                        Type = (int)OrganisationTypeCodeList.JobCenter
                    }
                }
            };

            await executor.InEventBroker().PublishEvent(@event);
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq();
    }
}