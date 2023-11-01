using FluentAssertions;
using Star.JobSearch.ClientApi.V3.Cv;
using Star.VisiteringOgStatus.CodeLists;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForAddressUpdatedTest
    {
        [Test] //Not running because of DS-13378
        public async Task PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Hent borgers CV og verificér korrekt adresse
                var cvBeforeUpdate = await executor.InJobSearch().AsJobCenter().Call(x => x.Cv.V3.GetCv());
                VerifyAddress(cvBeforeUpdate.ReturnValue, "Vermundsgade", "38", "2100", "København Ø");

                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await handle.WaitForAllEventsToComplete();

                // 4. Hent CV igen og verificér at adresse er opdateret
                var cvAfterUpdate = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());
                VerifyAddress(cvAfterUpdate.ReturnValue, "Gærtorvet", "1", "1799", "København");
            }
        }

        private static void VerifyAddress(GetCvResponseDto cv, string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
        {
            PersonAddressDto actual = cv.CvProfile.AddressContactInfo;
            actual.StreetName.Should().Be(streetName);
            actual.StreetBuildingIdentifier.Should().Be(streetBuildingIdentifier);
            actual.PostCodeIdentifier.Should().Be(postCodeIdentifier);
            actual.DistrictName.Should().Be(districtName);
        }

        private static IContainerEnvironmentBuilder CreateEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithBorgerkommunikationDb()
                .WithJobSearchWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation)
                .Build();
        }
    }
}