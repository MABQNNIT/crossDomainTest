using FluentAssertions;
using Moq;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.V2.Cv;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using System;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests
{
    [Parallelizable(ParallelScope.None)]
    public class CrossDomainTest
    {
        [Test]
        [Ignore("Testing pipeline")]
        public async Task Test3()
        {
            await ContainerEnvironmentBuilder.Create()
                .WithRabbitMq()
                .WithStagingDwh()
                .WithEksterneDataEventPublisher(new BorgerstamdataOpdateretEventV2BatchJob(Mock.Of<ICorrelationIdCollector>()), Guid.NewGuid())
                .Build()
                .StartAll();
        }

        [Test]
        [Ignore("Testing pipeline")]
        public async Task StartJobSearchDb()
        {
            await ContainerEnvironmentBuilder.Create()
                .WithJobSearchDb()
                .Build()
                .StartAll();
        }

        [Test]
        [Ignore("Testing pipeline")]
        public async Task StartJobSearchEventReceiver()
        {
            await ContainerEnvironmentBuilder.Create()
                .WithJobSearchDb()
                .WithRabbitMq()
                .WithJobSearchEventReceiver()
                .Build()
                .StartAll();
        }

        //Execute in cmd "dotnet test --filter Test2" in admin mode
        [Test]
        public async Task Test2()
        {
            TestPersonBuilder builder = TestPersonBuilder.Create()
                .InJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            ContainerEnvironmentBuilder environment = GetDefaultEnvironment();

            using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Hent borgers CV og verificér korrekt adresse
                GetCvResponseDto cv = await executor.InJobSearch().AsJobCenter().Call(x => x.Cv.V2.GetCv());

                VerifyAddress(cv, "Vermundsgade", "38", "2100", "København Ø");

                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteSql((db, testPerson) => InsertAddresseOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // 3. Afvent at JobsearchEventReceiver modtager event
                await executor.WaitForJobSearchEventReceiverConsumeEvent(10000);

                // 4. Hent CV igen og verificér at adresse er opdateret
                GetCvResponseDto cvAfterUpdate = await executor.InJobSearch().AsStar().Call(x => x.Cv.V2.GetCv());
                VerifyAddress(cvAfterUpdate, "Gærtorvet", "1", "1799", "København");
            }
        }

        [Test]
        public async Task DawaTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.Empty();

            var dawa = new DawaMockServerEndpoint("Simple1");
            var ankiroManagement = new AnkiroManagementMockServerEndpoint("Simple1");
            var ankiroSearch = new AnkiroSearchMockServerEndpoint("Simple1");

            ContainerEnvironmentBuilder environment = ContainerEnvironmentBuilder.Create()
                .WithJobSearchDb()
                .WithProfileData()
                .WithJobSearchWebApi(dawa, ankiroManagement, ankiroSearch)
                .WithCustomMockServer(dawa)
                .WithCustomMockServer(ankiroManagement)
                .WithCustomMockServer(ankiroSearch);

            using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InJobSearch().AsCitizen().Call(x => x.CvSoege.V1.Fritekstsoegning());
                await executor.InCustomMockServer(dawa).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(ankiroManagement).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(ankiroSearch).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            }
        }

        private static void VerifyAddress(GetCvResponseDto cv, string streetName, string streetBuildingIdentifier, string postCodeIdentifier, string districtName)
        {
            var actual = cv.CvProfile.AddressContactInfo;
            actual.StreetName.Should().Be(streetName);
            actual.StreetBuildingIdentifier.Should().Be(streetBuildingIdentifier);
            actual.PostCodeIdentifier.Should().Be(postCodeIdentifier);
            actual.DistrictName.Should().Be(districtName);
        }


        [Test]
        [Ignore("Denne test er afventer at Taxonomy kommer ind i rammeværket")]
        public async Task Test1()
        {
            TestPersonBuilder builder = TestPersonBuilder.Create()
                .InJobCenter("10100")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            ContainerEnvironmentBuilder environment = GetDefaultEnvironment();

            using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // 1. Hent stillingsbetegnelsen 'Helikoptorpilot' fra Taxonomy
                GetOccupationResponseDto occupation = await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupation("http://data.star.dk/esco/occupation/713b3b6a-7f49-405c-adfd-52f761bd70d6"));

                // 2. Opret 'Jeg søger job som' som 'Helikoptorpilot' i JobSearch
                await executor.InJobSearch().AsCitizen().Call(x => x.Joboenske.V1.CreateJoboensker(occupation.Occupation.ConceptUriDa));

                // 3. Deaktiver stillingsbetegnelsen 'Helikoptorpilot' i Taxonomy
                UpdateOccupationDto updateOccupationDto = new UpdateOccupationDto(occupation.Occupation.AdditionalInformation, occupation.Occupation.ConceptUriDa, occupation.Occupation.DescriptionDa, EscoStarStatusCodeList.Inaktiv, occupation.Occupation.EscoStarType, EuEscoStatusTypeCodeList.Opdateret, occupation.Occupation.PreferredLabelDa);
                await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.UpdateOccupation(new UpdateOccupationRequestDto(updateOccupationDto)));

                // 4. Afvent callback fra eventhandler
                executor.InJobSearch().OnEventHandledFrom(StarApplication.Taxonomy, async () =>
                {
                    // 5. Opret 'Jeg søger job som' som 'Helikoptorpilot' i JobSearch og forvent fejl
                    int expectedErrorCode = 8282;
                    await executor.InJobSearch().AsCitizen().ExpectErrorCode(expectedErrorCode, x => x.Joboenske.V1.CreateJoboensker(occupation.Occupation.ConceptUriDa));
                });

                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
            }
        }

        private ContainerEnvironmentBuilder GetDefaultEnvironment()
        {
            return ContainerEnvironmentBuilder.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithJobSearchEventReceiver();
            //.WithEksterneDataEventPublisher();
        }
    }
}