using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.V3.Cv;
using System;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{

    [TestFixture]
    public class PublishingEventForAddressUpdatedTest
    {
        [Test]
        public async Task FailedEventTest()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment);
            //.WithJobCenter("10100")
            //.WithPersonName()
            //.WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
            //.WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
            //.WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await executor.InBorgerkommunikation().WaitForConsumedEventFrom(StarApplication.EksterneData);
            }
        }

        [Test]
        public async Task PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Hent borgers CV og verificér korrekt adresse
                GetCvResponseDto cvBeforeUpdate = await executor.InJobSearch().AsJobCenter().Call(x => x.Cv.V3.GetCv());
                VerifyAddress(cvBeforeUpdate, "Vermundsgade", "38", "2100", "København Ø");

                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await executor.InJobSearch().WaitForConsumedEventFrom(StarApplication.EksterneData);

                // 4. Hent CV igen og verificér at adresse er opdateret
                GetCvResponseDto cvAfterUpdate = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.GetCv());
                VerifyAddress(cvAfterUpdate, "Gærtorvet", "1", "1799", "København");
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
                .WithBorgerkommunikationDb()
                //.WithJobSearchDb()
                //.WithJobSearchWebApi()
                //.WithJobSearchEventReceiver()
                .WithBorgerkommunikationEksterneDataEventreceiver()
                .WithBorgerkommunikationEventreceiver(StarApplication.EksterneData)
                .Build();
        }
    }
}