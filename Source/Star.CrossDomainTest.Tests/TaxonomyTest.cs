using Microsoft.Data.SqlClient;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using System.Net;
using UpdateOccupationDto = Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationDto;
using UpdateOccupationRequestDto = Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationRequestDto;
using FluentAssertions;
using Star.AuthAccessEngine.CrossDomainTest;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Polly.Utilities;
using Star.AuthAccessEngine.CodeLists;

namespace Star.CrossDomainTest.Tests;

public class TaxonomyTest
{
    [Test, Ignore("Waiting for a startup bug in auth access engine to be fixed")]
    public async Task CallTaxonomyAdmin()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithIdentityServerDb().WithIdentityServer()
            .WithAuthAccessDb().WithAuthAccess()
            .WithApiGateway()
            .WithTaxonomyDb().WithTaxonomyWebApi().WithTaxonomyAdmin()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await CreateIdentity(environment);
            var context = await executor.CreateTaxonomyAdminContext();
        }
    }

    [Test]
    //[Ignore("Not Done")]
    public async Task TaxonomyJobCenterGetOccupations()
    {
        IContainerEnvironmentBuilder environment = CreateTaxonomyEnvironment();

        string subjectSerialNumber = AuthAccessHelper.GenerateSubjectSerialNumber();

        TestPersonBuilder builder = TestPersonBuilder.Create(environment)
            .InAuthAccessEngine(x => x.CreateSystem2SystemIdentity(subjectSerialNumber)
                .WithAccessAsJobcenter(AuthAccessHelper.GetOrganisationCodeForJobcenterFrederiksberg(),
                    AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte(),
                    AuthAccessHelper.GetOrganisationCodeForJobcenterBallerup()));

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            var handle = await executor.InTaxonomy().AsJobCenter(AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte()).Call(x => x.EscoStar.V2.GetOccupations());

            //Assert.Contains("some occupation", handle.ReturnValue.Occupations.ToArray()); //Some relevant assertion that we have data
        }
    }

    [Test]
    [Ignore("Denne test er afventer at Taxonomy kommer ind i rammeværket - herefter bør den navngives korrekt")]
    public async Task TaxonomyAdvanced()
    {
        IContainerEnvironmentBuilder environment = CreateEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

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
    public async Task Taxonomy_AuthAccess_should_log_HttpRequest()
    {
        var environment = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await CreateIdentity(environment);

            try
            {
                _ = await executor.InTaxonomy()
                    .AsStar(StarApplication.Taxonomy)
                    .Call(x => x.EscoStar.V2.GetOccupations());
            }
            catch (Exception)
            {
                // TODO: JDA: fjern try/catch, når taxo virker igen.
                Console.WriteLine("executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations()) failed.");
            }

            var allLogs = (await environment.AuthAccess.WebApi!.LogFileReader.ReadLogLines()).ToList();
            
            Console.WriteLine($"Number of log entries: {allLogs.Count}.");

            var allLogsJson = LogLinesToJSon(allLogs);

            var authAccessLogs = await environment.AuthAccess.WebApi!.LogFileReader.ReadLogLines<LogEntry<FieldsWithData>>();
            var hasDataField = authAccessLogs.Where(a => a.Fields.Data != null).ToList();

            var webRequestStart = hasDataField.SingleOrDefault(d => d.Fields.Data!.ProcessTypeName == "WebRequestStart");
            webRequestStart.Should().NotBeNull();

            webRequestStart!.Fields.RequestPath
                .Should()
                .Be("/v1/WebServiceUserRead/domain/taxonomy/accessscopes");

            var webRequestEnd = hasDataField.SingleOrDefault(d => d.Fields.Data!.ProcessTypeName == "WebRequestEnd");

            // TODO: JDA: vi skal assert på korrekt response.

            webRequestEnd.Should().NotBeNull();
        }
    }

    [Test]
    //[Ignore("Denne test er afventer at IDS database seeding virker ordentligt")]
    public async Task Taxonomy_IdentityServer_should_log_HttpRequest()
    {
        var environment = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await CreateIdentity(environment);

            try
            {
                _ = await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations());
            }
            catch (Exception)
            {
                // TODO: JDA: fjern try/catch, når taxo virker igen.
                Console.WriteLine("executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations()) failed.");
            }

            var idsLogs = (await environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines()).ToList();

            idsLogs.Should().NotBeNull();

            // TODO: JDA this should be qualified, when the real http logging is imeplemented
            idsLogs.Should().Contain(log => log.Contains("HttpMethod"));

        }
    }

    [Test]
    public async Task Taxonomy_should_log_HttpRequest()
    {
        var environment = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await CreateIdentity(environment);

            try
            {
                _ = await executor.InTaxonomy()
                    .AsStar(StarApplication.Taxonomy)
                    .Call(x => x.EscoStar.V2.GetOccupations());
            }
            catch (Exception)
            {
                // TODO: JDA: fjern try/catch, når taxo virker igen.
                Console.WriteLine("executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations()) failed.");
            }


            var httpLogs = (await environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<LogEntry<FieldsWithData>>()).ToList();
            httpLogs.Should().NotBeNull();

            var webRequests = httpLogs.Where(l => l.Fields.Data != null).ToList();
            webRequests.Should().NotBeNull();

            var webRequestStart = webRequests.SingleOrDefault(d => d.Fields.Data!.ProcessTypeName == "WebRequestStart");
            webRequestStart.Should().NotBeNull();

            webRequestStart!.Fields.RequestPath
                .Should()
                .Be("/v2/EscoStar/occupations");

            var webRequestEnd = webRequests.SingleOrDefault(d => d.Fields.Data!.ProcessTypeName == "WebRequestEnd");

            // TODO: JDA: vi skal assert på korrekt response.
            webRequestEnd.Should().NotBeNull();
        }
    }

    [Test]
    [Ignore("Denne test er afventer implementering af TEK-1284 i IdentityServer")]
    public async Task Taxonomy_should_log_userAccess_denied()
    {
        var environment = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //await CreateIdentity(environment);

            try
            {
                _ = await executor.InTaxonomy()
                    .AsStar(StarApplication.Taxonomy)
                    .Call(x => x.EscoStar.V2.GetOccupations());
            }
            catch (Exception)
            {
                // TODO: JDA: fjern try/catch, når taxo virker igen.
                Console.WriteLine("executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations()) failed.");
            }

            var allLogs = (await environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines()).ToList();
            var allLogsJSon = LogLinesToJSon(allLogs);

            var logs = (await environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines<LogEntry<FieldsWithUserAccessInfo>>()).ToList();
            logs.Should().NotBeNull();

            var uniqueEntriesWithCorrelationId = logs.DistinctBy(l => l.Fields.CorrelationId);

            // JDA: Der burde kun være et enkelt CorrelationsId, men der er flere. Så testen fejler.
            var correltationId = uniqueEntriesWithCorrelationId.SingleOrDefault()?.Fields.CorrelationId;
            correltationId.Should().NotBeNull();

            var logsWithUserAccessInfo = logs.Where(l => l.Fields.CorrelationId == correltationId && l.Fields.IsValid);
            logsWithUserAccessInfo.Should().Contain(l => l.Fields.StatusCode == (int)HttpStatusCode.Unauthorized);
        }
    }

    private static string LogLinesToJSon(IEnumerable<string> logLines)
    {
        return $$"""{ "logs": [ {{string.Join(Environment.NewLine, logLines)}} ] }""";
    }

    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironment()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithTaxonomyDb()
            .WithIdentityServerDb()
            .WithAuthAccessDb()
            //.WithRabbitMq()
            //.WithIdentityServerDbSeeder()
            .WithIdentityServer()
            .WithAuthAccess()
            .WithApiGateway()
            .WithTaxonomyWebApi()
            //.WithTaxonomyAdmin()
            .Build();
        return environment;
    }


    private async Task CreateIdentity(IContainerEnvironmentBuilder environment,
        string displayName = "Test-user-001",
        string subjectSerialNumber = "cfd06518-68a0-4f9f-8129-fca8064ad2e5", // subject:SerialNumber for "Modernisering funktionscertifikat.pfx"
        int organisationId = 44)
    {
        ArgumentNullException.ThrowIfNull(environment.AuthAccess.Database);

        var connectionString = environment.AuthAccess.Database.GetConnectionString(true);

        await using var conn = new SqlConnection(connectionString);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @$"
                    DECLARE @IdentityId INT;

                    INSERT INTO[AuthAccessEngine].[Identity]
                        ([DisplayName], [Active], [LastLogon], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                    VALUES
                        ('{displayName}', 1, GETDATE(), GETDATE(), GETDATE(), NEWID(), '{{}}');
                    SET @IdentityId = SCOPE_IDENTITY();


                    INSERT INTO[AuthAccessEngine].[IdentityKey]
                        ([IdentityId], [IdentityTypeId], [KeyValue], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                    VALUES
                        (@IdentityId, 1, '{subjectSerialNumber}', GETDATE(), GETDATE(), NEWID(), '{{}}');

                    INSERT INTO[AuthAccessEngine].[UserOrganisation]
                        ([OrganisationId], [IdentityId], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                    VALUES
                        ({organisationId}, @IdentityId, GETDATE(), GETDATE(), NEWID(), '{{}}');
                ";

        conn.Open();
        cmd.ExecuteNonQuery();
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

public class HttpLogEntry : LogEntry
{
    public new FieldsWithData Fields { get; set; }

    public HttpLogEntry(DateTime timestamp, string level, string messageTemplate, string message, FieldsWithData fields) : base(timestamp, level, messageTemplate, message, fields)
    {
        Fields = fields;
    }
}

public static class TestIdentityCreatorExtensions
{
    public static ITestIdentityCreator CreateSystem2SystemIdentity(this ITestIdentityCreator testIdentityCreator, string subjectserialnumber = null)
    {
        testIdentityCreator
            .WithIdentityTypeId(IdentityTypeCodeList.System2System)
            .WithIdentityKey(subjectserialnumber ?? Guid.NewGuid().ToString("D"))
            .WithDisplayName("System to System Test Identity")
            .AsActiveIdentity()
            .WithLastLogon(DateTime.Today.AddMinutes(-30));

        return testIdentityCreator;
    }
}

