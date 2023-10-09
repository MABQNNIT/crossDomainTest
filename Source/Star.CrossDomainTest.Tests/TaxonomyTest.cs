using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Utilities.Zlib;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using Star.VirksomhedsIndsats.BusinessLogic.Features.Queries.JobAdApproval.GetNumberOfWaitingJobAdsForApproval;
using System.Configuration.Provider;
using System;

namespace Star.CrossDomainTest.Tests;

public class TaxonomyTest
{

    [Test]
    [Ignore("Denne test er afventer at Taxonomy kommer ind i rammev�rket - herefter b�r den navngives korrekt")]
    public async Task TaxonomyAdvanced()
    {
        IContainerEnvironmentBuilder environment = CreateEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // 1. Hent stillingsbetegnelsen 'Helikoptorpilot' fra Taxonomy
            var handle = await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.GetOccupation("http://data.star.dk/esco/occupation/713b3b6a-7f49-405c-adfd-52f761bd70d6"));

            // 2. Opret 'Jeg s�ger job som' som 'Helikoptorpilot' i JobSearch
            await executor.InJobSearch().AsCitizen().Call(x => x.Joboenske.V1.CreateJoboensker(handle.ReturnValue.Occupation.ConceptUriDa));

            // 3. Deaktiver stillingsbetegnelsen 'Helikoptorpilot' i Taxonomy
            UpdateOccupationDto updateOccupationDto = new UpdateOccupationDto(handle.ReturnValue.Occupation.AdditionalInformation, handle.ReturnValue.Occupation.ConceptUriDa, handle.ReturnValue.Occupation.DescriptionDa, EscoStarStatusCodeList.Inaktiv, handle.ReturnValue.Occupation.EscoStarType, EuEscoStatusTypeCodeList.Opdateret, handle.ReturnValue.Occupation.PreferredLabelDa);
            await executor.InTaxonomy().AsStar().Call(x => x.EscoStar.V2.UpdateOccupation(new UpdateOccupationRequestDto(updateOccupationDto)));

            //TODO: Rewrite
            // 4. Afvent callback fra eventhandler
            //executor.InJobSearch().OnEventHandledFrom(StarApplication.Taxonomy, async () =>
            //{
            //    // 5. Opret 'Jeg s�ger job som' som 'Helikoptorpilot' i JobSearch og forvent fejl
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
            .WithIdentityServerDb()
            .WithAuthAccessDb()
            //.WithRabbitMq()
            //.WithIdentityServerDbSeeder()
            .WithAuthAccess()
            .WithIdentityServer()
            .WithApiGateway()
            .WithTaxonomyWebApi()
            //.WithTaxonomyAdmin()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            var connectionString = environment.AuthAccess.Database.GetConnectionString(true);

            await using (var conn = new SqlConnection(connectionString))
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = GetCmdCommandText();
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            var result = await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations());
            var v = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<LogEntry>();
            var v2 = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines(LogLevel.Debug);
            var v3 = await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<LogEntry>(LogLevel.Information, LogLevel.Debug);
            var x = await environment.AuthAccess.WebApi!.LogFileReader.ReadLogLines<LogEntry>();
        }
    }

    private static string GetCmdCommandText()
    {
        return @"DECLARE @providerName VARCHAR(200) = 'System2System'
DECLARE @displayName VARCHAR(200) = 'JanD'
DECLARE @subjectSerialNumber VARCHAR(200) = '4e642f22-92e0-4d8f-8bcc-adf9b7ce39c5'
DECLARE @organisationId INT = 44


-- Husk at indsætte jeres egne værdier ifht.hvad i har brug for. Providername, displayname, key_value f.eks.subjectserialnumber
DECLARE @IdentityTypeId INT;
DECLARE @IdentityId INT;
        DECLARE @IdentityKeyId INT;
        DECLARE @UserOrganisationId INT;

        --Insert a new IdentityType
INSERT INTO[AuthAccessEngine].[IdentityType]
        ([Type], [ProviderName], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
VALUES
           (1, @providerName, GETDATE(), GETDATE(), NEWID(), '{}');
        SET @IdentityTypeId = SCOPE_IDENTITY();

        --Insert a new Identity
INSERT INTO[AuthAccessEngine].[Identity]
        ([DisplayName], [Active], [LastLogon], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
VALUES
           (@displayName, 1, GETDATE(), GETDATE(), GETDATE(), NEWID(), '{}');
        SET @IdentityId = SCOPE_IDENTITY();

        --Insert a new IdentityKey
INSERT INTO[AuthAccessEngine].[IdentityKey]
        ([IdentityId], [IdentityTypeId], [KeyValue], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
VALUES
           (@IdentityId, @IdentityTypeId, @subjectSerialNumber, GETDATE(), GETDATE(), NEWID(), '{}');
        SET @IdentityKeyId = SCOPE_IDENTITY();

        --Insert a new UserOrganisation
INSERT INTO[AuthAccessEngine].[UserOrganisation]
        ([OrganisationId], [IdentityId], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
VALUES
           (@organisationId, @IdentityId, GETDATE(), GETDATE(), NEWID(), '{}');
        SET @UserOrganisationId = SCOPE_IDENTITY();

        --Insert a new UserOrganisationAccessScope -- - nr.scope afgør hvilket scope du tilknytter din bruger
        INSERT INTO[AuthAccessEngine].[UserOrganisationAccessScope]
                   ([UserOrganisationId], [AccessScopeId], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
VALUES
           (@UserOrganisationId, 1, GETDATE(), GETDATE(), NEWID(), '{}'); ";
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