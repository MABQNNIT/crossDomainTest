using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.ClientApi.V3.Cv;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.DFDG.EksterneData.EventPublishing
{
    [TestFixture]
    public class CascadingEventsTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        public async Task PublishBorgerstamdataOpdateretEvent_WithAddressChange_ExpectAdressUpdatedAtPersonsCV()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager().WithDefaultCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertBorgerstamdataOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                IBatchJobResult handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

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

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                .WithJobSearch()
                .WithEksterneData()
                .WithBorgerkommunikation();
        }
    }
}