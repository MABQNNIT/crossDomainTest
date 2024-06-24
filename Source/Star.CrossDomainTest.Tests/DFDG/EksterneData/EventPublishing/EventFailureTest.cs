using Star.Borgerkommunikation.Events.Jobcentertilknytning.V2;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{

    [TestFixture]
    public class EventFailureTest : TestBase
    {
        [Test, Ignore("test")]
        [JiraIssue("TODO")]
        public async Task FailedEventTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var @event = new JobcentertilknytningOpdateretEvent
                {
                    JobcenterId = -1,
                    Personnummer = executor.TestPerson.CivilRegistrationIdentifier
                };

                // 2. Publicér event for ukendt borger og forvent fejl i processering af afledte events
                Assert.ThrowsAsync<EventConsumeFailedException>(async () =>
                {
                    await executor.InEventBroker().PublishEvent(@event);
                });
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerkommunikation()
                .WithEksterneData();
        }
    }
}