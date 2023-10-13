using Star.CrossDomainTest.Infrastructure;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForCprChangedTest
    {
        [Test] //Not running because of DS-13378
        public async Task PublishBorgerstamdataOpdateretEvent_WithCprChange_ExpectAccessToPersonsCvWithNewCpr()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithPersonName()
                .WithPersonAddress()
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv(x => { });

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Hent borgers CV på nuværende CPR nummer.
                var cvBeforeUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvBeforeUpdate.ReturnValue);

                // 2. Opdatér CPR i BI og afvikl EventPublisher
                string oldCivilRegistrationIdentifier = executor.TestPerson.CivilRegistrationIdentifier;
                string newCivilRegistrationIdentifier = executor.SwitchCpr();
                await executor.InEksterneData().ExecuteDbOperationAsync((db, _) => InsertCprChange(oldCivilRegistrationIdentifier, newCivilRegistrationIdentifier, db));
                IBatchJobResult handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await handle.WaitForAllEventsToComplete();

                // 4. Hent CV igen på borgerens nye CPR nummer.
                var cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvAfterUpdate.ReturnValue);
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithBorgerkommunikationDb()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation)
                .Build();
        }
    }
}