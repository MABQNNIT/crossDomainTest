using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.V2.Cv;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests
{
	public class CrossDomainTest
    {
        [Test]
        public async Task Test3()
        {
            IContainerEnvironmentBuilder environment = CreateFullEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                GetCvResponseDto cvBeforeUpdate = await executor.InJobSearch().AsJobCenter().Call(x => x.Cv.V2.GetCv());

                string newCpr = executor.SwitchCpr();

                GetCvResponseDto cvAfterUpdate = await executor.InJobSearch().AsStar().Call(x => x.Cv.V2.GetCv());
            }
        }
        
        [Test]
        public async Task DawaTest()
        {
            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
                .WithMockServerDawa("Simple1")
                .WithMockServerAnkiroManagement("Simple1")
                .WithMockServerAnkiroSearch("Simple1")
                .WithProfileData()
                .WithJobSearchDb()
                .WithRabbitMq()
                .WithJobSearchWebApi()
                .Build();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InJobSearch().AsCitizen().Call(x => x.CvSoege.V1.Fritekstsoegning());
                await executor.InCustomMockServer(environment.Dawa!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
            }
        }

        [Test]
        [Ignore("Denne test er afventer at Taxonomy kommer ind i rammeværket")]
        public async Task Test1()
        {
            IContainerEnvironmentBuilder environment = CreateFullEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .WithJobCenter("10100")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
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

        public static IContainerEnvironmentBuilder CreateFullEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithJobSearchDb()
                .WithJobSearchWebApi()
                .WithJobSearchEventReceiver()
                .Build();
        }

        [Test]
        [Ignore("Denne test er afventer at IDS database seeding virker ordentligt")]
        public async Task TestTax()
        {
            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create(true)
                .WithTaxonomyDb()
                .WithIDSDb()
                .WithRabbitMq()
                .WithIDS()
                .WithTaxonomyWebApi()
                .WithApiGateway()
                .Build();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                var result = await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupations());
            }
        }
    }
}