using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{

    [TestFixture]
    public class EventFailureTest
    {
        [Test]
        public async Task FailedEventTest()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Publicér event for ukendt borger
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 2. Forvent fejl ved processering af event
                Assert.ThrowsAsync<EventConsumeFailedException>(handle.WaitForAllEventsToComplete);
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithBorgerkommunikationDb()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .Build();
        }
    }
}