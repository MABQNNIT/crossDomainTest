using Star.CrossDomainTest.Infrastructure;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForMunicipalityChangedTest
    {
        [Test]
        public async Task PublishBorgerstamdataOpdateretEvent_WithMunicipalityChange_ExpectSeveralEffects()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10101")
                .WithMunicipality("101")
                .WithPersonName()
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                var Jobcentertilknytning = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(10101, Jobcentertilknytning.ReturnValue.Jobcentertilknytning.JobcenterKode);

                // Opdatér kommune i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertMunicipalityChange(157, db, testPerson));
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at BorgerkommunikationEventReceiver modtager event
                await handle.WaitForAllEventsToComplete();

                Jobcentertilknytning = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(15700, Jobcentertilknytning.ReturnValue.Jobcentertilknytning.JobcenterKode);

            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithBorgerkommunikationDb()
                .WithKontaktforloebDb()
                .WithBorgerkommunikationWebApi()
                .WithKontaktforloebWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation)
                .Build();
        }
    }
}