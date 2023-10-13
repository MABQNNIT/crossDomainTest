using FluentAssertions;
using Star.CrossDomainTest.Infrastructure;
using Star.JobSearch.ClientApi.V3.Cv;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class CascadingEventsTest
    {
        [Test]
        public async Task PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv(x => x.WithEverydayLifeInfo().WithJobTarget());

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                IBatchJobResult handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
                await handle.WaitForAllEventsToComplete();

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
                .WithJobSearchWebApi()
                .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation)
                .WithBorgerkommunikationDb()
                .WithBorgerkommunikationWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .Build();
        }
    }
}