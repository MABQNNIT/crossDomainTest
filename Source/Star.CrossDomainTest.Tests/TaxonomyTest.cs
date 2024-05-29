using Microsoft.Data.SqlClient;
using Star.AuthAccessEngine.CodeLists;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using System.Data;
using System.IO;
using System.Text.Json.Serialization;
using OrganisationTypeCodeList = Star.Foundation.Framework.CodeListEnums.OrganisationTypeCodeList;

namespace Star.CrossDomainTest.Tests;

public class TaxonomyTest
{
    [Test]
    [JiraIssue("TODO")]
    public async Task CallTaxonomyAdmin()
    {
        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithTaxonomy()
            .WithStarLogin()
            .WithTaxonomyAdmin();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        await CreateIdentity(executor.Environment);
        var context = await executor.CreateTaxonomyAdminContext();
        var frontPage = await context.GotoFrontPage();
        var loginPage = await frontPage.GotoLogin();

        await loginPage.VerifyButtonsExist();
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_OccupationsAsJobcenter_ShouldAllowReadNotWrite()
    {
        // Arrange
        var gentofte = AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte();
        var environmentBuilder = CreateTaxonomyEnvironment();
        var testPerson = TestPersonBuilder.Create()
            .WithCpr("1802970391")
            .WithJobCenterAccess(gentofte);

        await using var executor = await TestExecutor.Create(testPerson, environmentBuilder);
        
        // Write
        await executor.InTaxonomy().AsJobCenter(gentofte).ExpectErrorCode(4575, x => x.EscoStar.V1.CreateOccupation());

        //Read
        await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V1.CreateOccupation());

        var requestV1 = await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V1.GetOccupations());
        Assert.Greater(requestV1.ReturnValue.Occupations.Count, 0);

        var requestV2 = await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V2.GetOccupations());
        Assert.Greater(requestV2.ReturnValue.Occupations.Count, 0);
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_OccupationsAsUnknownOrganisation_ShouldNotAllowAccess()
    {
        // Arrange
        var environmentBuilder = CreateTaxonomyEnvironment();

        var testPerson = TestPersonBuilder.Create();

        await using var executor = await TestExecutor.Create(testPerson, environmentBuilder);
        const string unknownCaller = "12345"; // Organisation code that does not exist

        // Act
        var exceptionWrite = Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
            await executor.InTaxonomy().AsJobCenter(unknownCaller).Call(x => x.EscoStar.V1.CreateOccupation()));
        var exceptionRead = Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
            await executor.InTaxonomy().AsJobCenter(unknownCaller).Call(x => x.EscoStar.V2.GetOccupations()));

        // Assert
        Assert.NotNull(exceptionWrite);
        Assert.AreEqual(4575, exceptionWrite?.ErrorCode);

        Assert.NotNull(exceptionRead);
        Assert.AreEqual(4575, exceptionRead?.ErrorCode);
    }

    [Test]
    [JiraIssue("TODO")]
    [Ignore("Denne test er afventer at Taxonomy kommer ind i rammeværket - herefter bør den navngives korrekt")]
    public async Task TaxonomyAdvanced()
    {
        var environmentBuilder = CreateEnvironmentBuilder();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        // 1. Hent stillingsbetegnelsen 'Helikoptorpilot' fra Taxonomy
        var handle = await executor.InTaxonomy().AsStar().Call(x =>
            x.EscoStar.V2.GetOccupation(
                "http://data.star.dk/esco/occupation/713b3b6a-7f49-405c-adfd-52f761bd70d6"));

        // 2. Opret 'Jeg søger job som' som 'Helikoptorpilot' i JobSearch
        await executor.InJobSearch().AsCitizen().Call(x =>
            x.Joboenske.V1.CreateJoboensker(handle.ReturnValue.Occupation.ConceptUriDa));

        // 3. Deaktiver stillingsbetegnelsen 'Helikoptorpilot' i Taxonomy
        var updateOccupationDto = new UpdateOccupationDto(handle.ReturnValue.Occupation.AdditionalInformation,
            handle.ReturnValue.Occupation.ConceptUriDa, handle.ReturnValue.Occupation.DescriptionDa,
            EscoStarStatusCodeList.Inaktiv, handle.ReturnValue.Occupation.EscoStarType,
            EuEscoStatusTypeCodeList.Opdateret, handle.ReturnValue.Occupation.PreferredLabelDa);
        await executor.InTaxonomy().AsStar().Call(x =>
            x.EscoStar.V2.UpdateOccupation(new UpdateOccupationRequestDto(updateOccupationDto)));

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

    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_AuthAccess_should_log_HttpRequest()
    {
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        
        _ = await executor.InTaxonomy()
            .AsStar(StarApplication.Taxonomy)
            .Call(x => x.EscoStar.V2.GetOccupations());

        var authAccessLogs = (await executor.Environment.AuthAccessEngine.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(LogLevel.Information)).ToList();
        authAccessLogs.Should().NotBeNull();

        var requestLog = authAccessLogs.SingleOrDefault(req => req.Metadata?.EventId?.Name == "RequestLog");
        requestLog.Should().NotBeNull();
        requestLog?.Url.Path.Should().Be("/v1/UserAccessScopes/domain/taxonomy/accessscopes");

        var responseLog = authAccessLogs.SingleOrDefault(req => req.Metadata?.EventId?.Name == "ResponseLog");
        responseLog.Should().NotBeNull();
        responseLog?.Url.Path.Should().Be("/v1/UserAccessScopes/domain/taxonomy/accessscopes");
        responseLog?.Http.RequestId.Should().Be(requestLog?.Http.RequestId);
        responseLog?.Labels.CorrelationId.Should().Be(requestLog?.Metadata?.CorrelationId);
    }


    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_IdentityServer_should_log_HttpRequest()
    {
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        _ = await executor.InTaxonomy().AsStar(StarApplication.Taxonomy)
            .Call(x => x.EscoStar.V2.GetOccupations());

        var idsLogs =
            (await executor.Environment.IdentityServer.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(LogLevel.Information)).ToList();
        idsLogs.Should().NotBeNull();

        var requestLog = idsLogs.Find(req => req.EcsMessage?.HttpMethod == "GET"
                                             && req.Url?.Path == "/.well-known/openid-configuration");

        requestLog.Should().NotBeNull();

        var responseLog = idsLogs.SingleOrDefault(le => le.Http?.RequestId == requestLog!.Http.RequestId
            && !string.IsNullOrEmpty(le.Metadata?.CorrelationId)
            && le.Metadata?.CorrelationId == requestLog.Metadata?.CorrelationId
            && !string.IsNullOrEmpty(le.Labels.MessageType)
            && le.Labels.MessageType == "RequestEnd"
        );

        responseLog.Should().NotBeNull();
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_should_log_HttpRequest()
    {
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        
        _ = await executor.InTaxonomy()
            .AsStar(StarApplication.Taxonomy)
            .Call(x => x.EscoStar.V2.GetOccupations());

        var taxonomyLogs =
            (await executor.Environment.Taxonomy.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(
                LogLevel.Information)).ToList();
        taxonomyLogs.Should().NotBeNull();

        var requestLog = taxonomyLogs.SingleOrDefault(req => req.Metadata?.EventId?.Name == "RequestResponseLog");
        requestLog.Should().NotBeNull();
        requestLog!.Url.Path.Should().Be("/v2/EscoStar/occupations");
        requestLog!.Http.RequestMethod.Should().Be("GET");
    }

    [Test]
    [JiraIssue("TODO")]
    [Ignore("CorrelationId is currently not logged correctly")]
    public async Task Taxonomy_should_log_WebsUserAccess()
    {
        // ***** Arrange ***** 
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

        var subjectSerialNumber = TestExecutor.ExtractGuid(Constants.StarClientCert.SubjectName);

        var builder = TestPersonBuilder.Create();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);

        var conceptUriDaToTest = "TestConceptsUriDa";
        _ = await CreateOcupation(executor, conceptUriDaToTest);

        var updateOccupationDto = new UpdateOccupationDto(
            additionalInformation: "Version 1.0",
            descriptionDa: "123",
            escoStarStatus: EscoStarStatusCodeList.Inaktiv,
            escoStarType: EscoStarTypeCodeList.IkkeDefineret,
            preferredLabelDa: "Militært arbejde",
            conceptUriDa: conceptUriDaToTest,
            euescoStatusType: EuEscoStatusTypeCodeList.Opdateret
        );

        // ***** Act ***** 
        _ = await executor.InTaxonomy()
            .AsStar(StarApplication.Taxonomy)
            .Call(x => x.EscoStar.V2.UpdateOccupation(new UpdateOccupationRequestDto(updateOccupationDto)));

        // ***** Assert ***** 

        var correlationIdCollector = (ICorrelationIdCollector)executor.ServiceProvider.GetService(typeof(ICorrelationIdCollector))!;
        var latestCorrelationId = correlationIdCollector.GetLatestCorrelationId().ToString();

        // ApiGateway
        var apiGatewayLogs = await GetLogs(executor.Environment.ApiGateway.WebApi!, latestCorrelationId);

        // Taxonomy
        var taxonomyLogs = await GetLogs(executor.Environment.Taxonomy.WebApi!, latestCorrelationId);

        // IdentityServer
        var identityServiceLogs = await GetLogs(executor.Environment.IdentityServer.WebApi!, latestCorrelationId);

        // AuthAccessEngine
        var authAccessLogs = await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, latestCorrelationId);

        var allCorrelatedLogs = new List<EcsLogEntry>();
        allCorrelatedLogs.AddRange(apiGatewayLogs);
        allCorrelatedLogs.AddRange(taxonomyLogs);
        allCorrelatedLogs.AddRange(identityServiceLogs);
        allCorrelatedLogs.AddRange(authAccessLogs);

        var logWithActiveOrganisation = allCorrelatedLogs.FirstOrDefault(l => l.Labels.XActiveOrganisation != null);
        logWithActiveOrganisation.Should().NotBeNull();

        var activeUserOrganisation = JsonSerializer.Deserialize<EcsActiveOrganisation>(logWithActiveOrganisation.Labels.XActiveOrganisation);
        activeUserOrganisation.OrganisationType.Should().Be(5);
        activeUserOrganisation.OrganisationCode.Should().Be("16");


        var logWithRequestUserMetadata = allCorrelatedLogs.FirstOrDefault(l => l.Labels.XRequestUserMetadata != null);
        logWithRequestUserMetadata.Should().NotBeNull();

        var requestUserMetadata = JsonSerializer.Deserialize<EcsRequestUserMetadata>(logWithActiveOrganisation.Labels.XRequestUserMetadata);
        requestUserMetadata.ActiveOrganisation.OrganisationType.Should().Be(5);
        requestUserMetadata.ActiveOrganisation.OrganisationCode.Should().Be("16");
        requestUserMetadata.UserStructure.UserFullName.Should().Be("identifier");
        requestUserMetadata.UserStructure.UserIdentifier.Should().Be("fullname");
        requestUserMetadata.UserStructure.UserType.Should().Be(2);

        var logsWithCertificate = allCorrelatedLogs.FirstOrDefault(l => l.Labels.Certificate != null);
        logsWithCertificate.Should().NotBeNull();
        logsWithCertificate.Labels.Certificate.Should().Contain($"SERIALNUMBER=UI:DK-O:G:{subjectSerialNumber}");

        var logWithRequestBody = allCorrelatedLogs.FirstOrDefault(l => l.Labels.Body != null);
        logWithRequestBody.Should().NotBeNull();

        var loggedRequestBody = JsonSerializer.Deserialize<TaxonomyRequestBody>(logWithRequestBody.Labels.Body);
        loggedRequestBody.Occupation.ConceptUriDa.Should().Be(conceptUriDaToTest);
    }

    [Test]
    [JiraIssue("TODO")]
    [Ignore("CorrelationId is currently not logged correctly")]
    public async Task Taxonomy_flow_should_have_same_CorrelationId_all_the_way()
    {
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            _ = await executor.InTaxonomy()
                .AsStar(StarApplication.Taxonomy)
                .Call(x => x.EscoStar.V2.GetOccupations());

            var correlationIdCollector = (ICorrelationIdCollector)executor.ServiceProvider.GetService(typeof(ICorrelationIdCollector))!;
            var latestCorrelationId = correlationIdCollector.GetLatestCorrelationId().ToString();

            Console.WriteLine($"GetLatestCorrelationId: {latestCorrelationId}");

            await WriteLog(executor, executor.Environment.ApiGateway);
            await WriteLog(executor, executor.Environment.Taxonomy);
            await WriteLog(executor, executor.Environment.IdentityServer);
            await WriteLog(executor, executor.Environment.AuthAccessEngine);

            // ApiGateway
            var apiGatewayLogs = (await executor.Environment.ApiGateway.WebApi!.LogReader.ReadLogLines<EcsLogEntry>())
                .Where(logEntry => logEntry.Labels.CorrelationId == latestCorrelationId)
                .ToList();

            apiGatewayLogs.Should().NotBeNullOrEmpty();


            // Taxonomy
            var taxonomyLogs = (await executor.Environment.Taxonomy.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(LogLevel.Information))
                .Where(logEntry => logEntry.Labels.CorrelationId == latestCorrelationId)
                .ToList();

            taxonomyLogs.Should().NotBeNullOrEmpty();

            // IdentityServer
            var identityServiceLogs = (await executor.Environment.IdentityServer.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(LogLevel.Information))
                .Where(logEntry => logEntry.Labels.CorrelationId == latestCorrelationId)
                .ToList();

            identityServiceLogs.Should().NotBeNullOrEmpty();

            // AuthAccessEngine
            var authAccessLogs = (await executor.Environment.AuthAccessEngine.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(LogLevel.Information))
                .Where(logEntry => logEntry.Labels.CorrelationId == latestCorrelationId)
                .ToList();

            authAccessLogs.Should().NotBeNullOrEmpty();

            DisplayCorrelationIdsInLogs(apiGatewayLogs, "ApiGateway");
            DisplayCorrelationIdsInLogs(taxonomyLogs, "Taxonomy");
            DisplayCorrelationIdsInLogs(identityServiceLogs, "IdentityService");
            DisplayCorrelationIdsInLogs(authAccessLogs, "AuthAccess");
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task Taxonomy_ApiGateway_Idempotent_header_should_be_forwarded()
    {
        const string idempotentHeader = "1234563";
        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        var subjectSerialNumber =
            TestExecutor.ExtractGuid(Constants.StarClientCert.SubjectName);
        
        _ = await executor.InTaxonomy()
            .AsStar(StarApplication.Taxonomy)
            .Call(x => x.EscoStar.V2.GetOccupations(idempotentHeader));
        var taxonomyLogs =
            (await executor.Environment.Taxonomy.WebApi!.LogReader.ReadLogLines<EcsLogEntry>(
                LogLevel.Information)).ToList();
        taxonomyLogs.Should().NotBeNull();

        var requestLog = taxonomyLogs.SingleOrDefault(req => req.Metadata?.EventId?.Name == "RequestLog");
        requestLog.Should().NotBeNull();
        requestLog?.Url.Path.Should().Be("/v2/EscoStar/occupations");
        requestLog?.Labels.IdempotentHeader.Should().Be(idempotentHeader);
    }

    [Test]
    [JiraIssue("TODO")]
    [Ignore("Denne test er afventer implementering af TEK-1284 i IdentityServer")]
    public async Task Taxonomy_should_log_userAccess_denied()
    {
        var environmentBuilder = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        try
        {
            _ = await executor.InTaxonomy()
                .AsStar(StarApplication.Taxonomy)
                .Call(x => x.EscoStar.V2.GetOccupations());
        }
        catch (Exception)
        {
            // TODO: JDA: fjern try/catch, når taxo virker igen.
            Console.WriteLine(
                "executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations()) failed.");
        }

        var allLogs = (await executor.Environment.IdentityServer.WebApi!.LogReader.ReadLogLines()).ToList();
        var allLogsJSon = LogLinesToJSon(allLogs);

        var logs = (await executor.Environment.IdentityServer.WebApi!.LogReader.ReadLogLines<EcsLogEntry>())
            .ToList();
        logs.Should().NotBeNull();
    }

    private static async Task<List<EcsLogEntry>> GetLogs(WebApiContainer webApi, string latestCorrelationId)
    {
        var logs = (await webApi.LogReader.ReadLogLines<EcsLogEntry>())
            .Where(logEntry => logEntry.Labels.CorrelationId == latestCorrelationId)
            .ToList();

        logs.Should().NotBeNullOrEmpty();
        return logs;
    }

    private static string LogLinesToJSon(IEnumerable<string> logLines)
    {
        return $$"""{ "logs": [ {{string.Join(Environment.NewLine, logLines)}} ] }""";
    }

    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironment()
    {
        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithTaxonomy();
        return environmentBuilder;
    }

    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironmentWithJsonLogs()
    {
        var customizer = new ContainerEnvironmentCustomizer();
        customizer.Add(ContainerEnvironmentName.AuthAccess, ContainerEnvironmentCustomizations.FormatConsoleLoggingAsJson);
        customizer.Add(ContainerEnvironmentName.IdentityServer, ContainerEnvironmentCustomizations.FormatConsoleLoggingAsJson);
        customizer.Add(ContainerEnvironmentName.Taxonomy, ContainerEnvironmentCustomizations.FormatConsoleLoggingAsJson);
        customizer.Add(ContainerEnvironmentName.ApiGateway, ContainerEnvironmentCustomizations.FormatConsoleLoggingAsJson);
        return ContainerEnvironmentBuilderFactory.Create(customizer)
            .WithTaxonomy();
    }

    private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithJobSearch()
            .WithEksterneData();
    }

    private static string ToIndentedJSon<TEntity>(TEntity infoLogs)
    {
        return JsonSerializer.Serialize(infoLogs, new JsonSerializerOptions { WriteIndented = true });
    }

    private static void DisplayCorrelationIdsInLogs(List<EcsLogEntry> logs, string name)
    {
        var correlationIds = logs
            .DistinctBy(l => l.Labels.CorrelationId)
            .Select(l => l.Labels.CorrelationId);

        Console.WriteLine($"XCorrelationIds in ({name}): {string.Join(Environment.NewLine, correlationIds)}{Environment.NewLine}--------");
    }

    private static async Task WriteLog(TestExecutor executor, IWebApi webApi)
    {
        var environmentCode = executor.Environment.GetEnvironmentCode();
        var logLines = await webApi.WebApi!.LogReader.ReadLogRaw();
        var logText = string.Join(',', logLines);
        var filename = $"{webApi.WebApi.Name}.log";
        var dir = Path.Join(Path.GetTempPath(), "CorrelationIdTests");
        Directory.CreateDirectory(dir);

        var filePath = Path.Join(dir, filename);

        await using var writer = File.CreateText(filePath);
        await writer.WriteAsync("{\"logs\": [");
        await writer.WriteAsync(logText);
        await writer.WriteAsync("]}");

        Console.WriteLine(filePath);
    }

    private static void PrintCorrelationId(List<EcsLogEntry> logs, string name)
    {
        Console.WriteLine(name);
        logs.Where(l => l.Labels.CorrelationId != null).DistinctBy(l => l.Labels.CorrelationId).ToList().ForEach(l => Console.WriteLine(l.Labels.CorrelationId));
        Console.WriteLine("------------------");
        Console.WriteLine();
    }

    private static async Task<List<EcsLogEntry>> GetLogsEcsLogEntries(WebApiContainer webApiContainer, params LogLevel[] logLevels)
    {
        if (logLevels.Length == 0)
            logLevels = new[] { LogLevel.Information };

        return (await webApiContainer.LogReader.ReadLogLines<EcsLogEntry>(logLevels)).ToList();
    }

    private static async Task<OccupationDto> CreateOcupation(
        TestExecutor testExecutor,
        string conceptUriDa = "TestConceptsUriDa")
    {
        var occupationDto = new OccupationDto(
            additionalInformation: "",
            aliases: Array.Empty<AliasDto>(),
            conceptUriDa: conceptUriDa,
            conceptUriEu: "",
            definition: "",
            descriptionDa: "",
            descriptionEu: "",
            escoStarStatus: EscoStarStatusCodeList.Inaktiv,
            escoStarType: EscoStarTypeCodeList.IkkeDefineret,
            escoStatus: "",
            euescoStatusType: EuEscoStatusTypeCodeList.Ny,
            iscoCode: "",
            iscoGroup: "",
            modifiedByEuDateTime: null,
            parentConceptUriDa: null,
            preferredLabelDa: "",
            preferredLabelEu: "",
            preferredLabelsForeign: Array.Empty<PreferredLabelForeignDto>(),
            regulatedProfessionNote: "",
            schemes: Array.Empty<SchemeDto>(),
            scopeNote: "",
            tags: Array.Empty<TagDto>(),
            validFrom: DateTime.Now.AddDays(-60),
            validTo: DateTime.Now.AddDays(60)
        );

        var connectionString = testExecutor.Environment.Taxonomy.Database.GetConnectionString(true);

        await using var conn = new SqlConnection(connectionString);
        await using var cmd = conn.CreateCommand();
        cmd.Parameters.Add(nameof(occupationDto.ConceptUriDa), SqlDbType.Char).Value = occupationDto.ConceptUriDa;
        cmd.Parameters.Add(nameof(occupationDto.EscoStarStatus), SqlDbType.Int).Value = occupationDto.EscoStarStatus;
        cmd.Parameters.Add(nameof(occupationDto.EscoStarType), SqlDbType.Int).Value = occupationDto.EscoStarType;
        cmd.Parameters.Add(nameof(occupationDto.EuescoStatusType), SqlDbType.Int).Value = occupationDto.EuescoStatusType;

        cmd.CommandText = @"
INSERT INTO [Esco].[Occupation]
(
    ConceptUriDa,
    EscoStarStatus,
    EscoStarType,
    ExternalVersionIdentifier,
    MetadataJson,
    EUESCOStatusType
)
VALUES
(
    @ConceptUriDa,
    @EscoStarStatus,
    @EscoStarType,
    NEWID(),
    '{}',
    @EUESCOStatusType
)";

        conn.Open();
        cmd.ExecuteNonQuery();

        return occupationDto;
    }
}

public class TaxonomyRequestBody
{
    [JsonPropertyName("occupation")]
    public TaxonomyOccupation Occupation { get; set; }
}

public class TaxonomyOccupation
{
    [JsonPropertyName("additionalInformation")]
    public string? AdditionalInformation { get; set; }

    [JsonPropertyName("conceptUriDa")]
    public string? ConceptUriDa { get; set; }

    [JsonPropertyName("descriptionDa")]
    public string? DescriptionDa { get; set; }

    [JsonPropertyName("escoStarStatus")]
    public int EscoStarStatus { get; set; }

    [JsonPropertyName("escoStarType")]
    public int EscoStarType { get; set; }

    [JsonPropertyName("euescoStatusType")]
    public int EuescoStatusType { get; set; }

    [JsonPropertyName("preferredLabelDa")]
    public string? PreferredLabelDa { get; set; }
}
