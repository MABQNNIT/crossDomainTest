using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{

    [TestFixture]
    public class EventFailureTest
    {
        [Test]
        public async Task FailedEventTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                // 1. Indsæt data i Staging DB
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));

                // 2. Publicér event for ukendt borger og forvent fejl i processering af afledte events
                Assert.ThrowsAsync<EventConsumeFailedException>(async () =>
                {
                    await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
                });
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithBorgerkommunikationDb()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithEksterneDataEventPublisher();
        }
    }
}