using Microsoft.Extensions.Logging;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;

namespace Star.CrossDomainTest.Tests;

public class TaxonomyTest
{

    [Test]
    [Ignore("Denne test er afventer at Taxonomy kommer ind i rammeværket - herefter bør den navngives korrekt")]
    public async Task TaxonomyAdvanced()
    {
        IContainerEnvironmentBuilder environment = CreateEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagPengeModtager(environment);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // 1. Hent stillingsbetegnelsen 'Helikoptorpilot' fra Taxonomy
            var handle = await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupation("http://data.star.dk/esco/occupation/713b3b6a-7f49-405c-adfd-52f761bd70d6"));

            // 2. Opret 'Jeg søger job som' som 'Helikoptorpilot' i JobSearch
            await executor.InJobSearch().AsCitizen().Call(x => x.Joboenske.V1.CreateJoboensker(handle.ReturnValue.Occupation.ConceptUriDa));

            // 3. Deaktiver stillingsbetegnelsen 'Helikoptorpilot' i Taxonomy
            UpdateOccupationDto updateOccupationDto = new UpdateOccupationDto(handle.ReturnValue.Occupation.AdditionalInformation, handle.ReturnValue.Occupation.ConceptUriDa, handle.ReturnValue.Occupation.DescriptionDa, EscoStarStatusCodeList.Inaktiv, handle.ReturnValue.Occupation.EscoStarType, EuEscoStatusTypeCodeList.Opdateret, handle.ReturnValue.Occupation.PreferredLabelDa);
            await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.UpdateOccupation(new UpdateOccupationRequestDto(updateOccupationDto)));

            //TODO: Rewrite
            // 4. Afvent callback fra eventhandler
            //executor.InJobSearch().OnEventHandledFrom(StarApplication.Taxonomy, async () =>
            //{
            //    // 5. Opret 'Jeg søger job som' som 'Helikoptorpilot' i JobSearch og forvent fejl
            //    int expectedErrorCode = 8282;
            //    await executor.InJobSearch().AsCitizen().ExpectErrorCode(expectedErrorCode, x => x.Joboenske.V1.CreateJoboensker(occupation.Occupation.ConceptUriDa));
            //});

            await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);
        }
    }

    [Test]
    //[Ignore("Denne test er afventer at IDS database seeding virker ordentligt")]
    public async Task TaxonomySimple()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithTaxonomyDb()
            //.WithIdentityServerDb()
            //.WithAuthAccessDb()
            .WithRabbitMq()
            //.WithAuthAccess()
            //.WithIdentityServer()
            //.WithApiGateway()
            .WithTaxonomyWebApi()
            //.WithTaxonomyAdmin()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //var result = await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupations());
            var v = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<LogEntry>();
            var v2 = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines(LogLevel.Debug);
            var v3 = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<LogEntry>(LogLevel.Information, LogLevel.Debug);
        }
    }

    public static IContainerEnvironmentBuilder CreateEnvironment()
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
}