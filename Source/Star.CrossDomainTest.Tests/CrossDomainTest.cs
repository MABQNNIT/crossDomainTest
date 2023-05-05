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
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests
{
    public class CrossDomainTest
    {
        //Execute in cmd "dotnet test --filter Test2" in admin mode
        [Test]
        public async Task Test2()
        {
            ContainerEnvironmentBuilder environment = ContainerEnvironmentBuilder.CreateFullEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .InJobCenter("10100")
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

            using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InJobSearch().ExecuteDbOperationAsync(async (helper, person) =>
                {
                    await helper.QueryAsync(command =>
                    {
                        //command.CommandText = $"SELECT Count(*) FROM cv.C WHERE CivilRegistrationIdentifier = '{person.CivilRegistrationIdentifier}'";
                        command.CommandText = $"EXEC cv.ReadCvCore '{person.CivilRegistrationIdentifier}'";
                        var rows = command.ExecuteScalar();
                        
                        Console.WriteLine("Kasper: OK: " + rows);
                    });
                });

                // 1. Hent borgers CV og verificér korrekt adresse
                GetCvResponseDto cv = await executor.InJobSearch().AsJobCenter().Call(x => x.Cv.V2.GetCv());

                VerifyAddress(cv, "Vermundsgade", "38", "2100", "København Ø");

                // 2. Opdatér adresse i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertAddresseOpdateretEventData("Gærtorvet", "1", "1799", "København", db, testPerson));
                await executor.InEksterneData().RunBatchJob(environment, x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
                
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
            ContainerEnvironmentBuilder environment = ContainerEnvironmentBuilder.Create()
                .WithDawaMockServer("Simple1")
                .WithAnkiroManagementMockServer("Simple1")
                .WithAnkiroSearchMockServer("Simple1")
                .WithJobSearchDb()
                .WithProfileData()
                .WithJobSearchWebApi();

            TestPersonBuilder builder = TestPersonBuilder.Empty();

            using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InJobSearch().AsCitizen().Call(x => x.CvSoege.V1.Fritekstsoegning());
                await executor.InCustomMockServer(environment.Dawa!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(environment.AnkiroManagement!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
                await executor.InCustomMockServer(environment.AnkiroSearch!).Verify(apiResponse => { apiResponse.Requests.Count.Should().Be(1); });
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
            ContainerEnvironmentBuilder environment = ContainerEnvironmentBuilder.CreateFullEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .InJobCenter("10100")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithCv();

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

                await executor.InEksterneData().RunBatchJob(environment, x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
            }
        }
    }
}