using Star.CrossDomainTest.Infrastructure;
using Star.JobSearch.ClientApi.V3.Cv;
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
                GetCvResponseDto cvBeforeUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvBeforeUpdate);

                // 2. Opdatér CPR i BI og afvikl EventPublisher
                string oldCivilRegistrationIdentifier = executor.TestPerson.CivilRegistrationIdentifier;
                string newCivilRegistrationIdentifier = executor.SwitchCpr();
                await executor.InEksterneData().ExecuteDbOperationAsync((db, _) => InsertCprChange(oldCivilRegistrationIdentifier, newCivilRegistrationIdentifier, db));
                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await executor.InJobSearch().WaitForConsumedEventFrom(StarApplication.EksterneData);

                // 4. Hent CV igen på borgerens nye CPR nummer.
                GetCvResponseDto cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvAfterUpdate);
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
                .WithJobSearchEventReceiver(StarApplication.EksterneData)
                .Build();
        }
    }
}