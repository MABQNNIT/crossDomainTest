using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.EksternKommunikation.Events.Security.V1;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Security;

internal class IamTest : TestBase
{
    [Test, Owner(Team.Faellesteknisk)]
    [JiraIssue("TODO")]
    public async Task TestIam()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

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
                        Type = (int)OrganisationTypeCodeList.JobCenter,
                        AccessRoles = [],
                        BusinessRoles = []
                    }
                },
            };

            await executor.InEventBroker().PublishEvent(@event);
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty().WithJobSearch(); //just pick any component that will start up rabbit mq
    }
}