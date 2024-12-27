
//CONTENT IN THIS FILE MUST BE REWRITTEN TO KUBERNETES-PLATFORM











//using Microsoft.Data.SqlClient;
//using Star.CrossDomainTest.Infrastructure.Attributes;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
//using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
//using Star.Foundation.Framework.ErrorHandling;
//using Star.Foundation.WebApiCore.TestSuite.Attributes;
//using Star.Taxonomy.Esco.Services.ClientApi.Shared;
//using Star.Taxonomy.Esco.Services.ClientApi.V1.EscoStar;
//using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
//using System.Data;
//using System.IO;
//using System.Text.Json.Serialization;

//namespace Star.CrossDomainTest.Tests.DFDG.Taxonomy;

////TODO: Reorganize the tests to improve readability
//public class TaxonomyTest : TestBase
//{
//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    [Category("UiTest")]
//    [Ignore("Because of an event hook in Star.Foundation on OnRedirectToIdentityProvider http is redirected to https. Needs to be fixed")]
//    public async Task CallTaxonomyAdmin()
//    {
//        /* For the flow to run, the following needs to be updated, e.g. using customization as they can break the other tests:
//         * 
//         * WithIdentityServerWebApi:
//         * Issuer should be changed to builder.Context.ContainerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(port)
//         * .WithEnvironment("StarLoginSettings__BaseUrl", context.ContainerEnvironment.StarLoginUi.ToDockerExternalHttpEndpoint(starLoginPort))
//         * .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableUnsecureHttpTraffic}", "true")
//         * .WithPortBinding(port, 80)
//         * 
//         * WithStarLoginUI:
//         * .WithEnvironment("PUBLIC_BFF_API_URL", builder.Context.ContainerEnvironment.StarLoginUi.ToDockerExternalHttpEndpoint(port))
//         * .WithPortBinding(port, 80)
//         * 
//         * WithTaxonomyAdminUi:
//         * .WithEnvironment("PUBLIC_API_URL", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpEndpoint(bffPort) + "/bff")
//         * .WithEnvironment("PUBLIC_LOGIN_URL", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpEndpoint(bffPort) + "/bff/duendebff/login")
//         * .WithEnvironment("BFF_URL", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpEndpoint(bffPort))
//         * .WithPortBinding(appPort, 80)
//         * 
//         * WithTaxonomyAdminBff:
//         * var appPort = PortManager.Instance.GetIncrementedWebAppPort(context.GetName("taxonomyadmin"));
//         * var idsPort = PortManager.Instance.GetIncrementedWebApiPort(context.GetName("identityserverbackend"));
//         * var authority = context.ContainerEnvironment.IdentityServer.ToDockerHttpEndpoint(context.GetName("identityserverbackend"));
//         * var issuer3 = context.ContainerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(idsPort);
//         * 
//         * .WithEnvironment("UI_URL_BROWSER", $"http://taxonomy-admin-ui.star.localhost:{appPort}")
//         * .WithEnvironment("UI_URL_SERVER", $"http://taxonomy-admin-ui.star.localhost:{appPort}")
//         * .WithEnvironment("OpenIdConnectSettings__Authority", authority2)
//         * .WithEnvironment("OpenIdConnectSettings__ValidIssuer", issuer3)
//         * .WithEnvironment("TaxonomyAdminBffOptions__TaxonomyServiceUrl", context.ContainerEnvironment.ApiGateway.WebApi!.ToDockerHttpEndpoint())
//         * .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableUnsecureHttpTraffic}", "true")
//         * .WithPortBinding(apiPort, 80)                
//        */

//        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
//            .WithTaxonomy()
//            .WithStarLogin()
//            .WithTaxonomyAdmin();

//        var builder = TestPersonBuilder.NoTestPerson();

//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
//        var context = await executor.CreateTaxonomyAdminContext();
//        var frontPage = await context.GotoFrontPage();
//        var loginPage = await frontPage.GotoLogin();

//        await loginPage.VerifyButtonsExist();
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    [Ignore("TODO: Fix senere")]
//    public async Task Taxonomy_OccupationsAsJobcenter_ShouldAllowReadNotWrite()
//    {
//        // Arrange
//        var gentofte = AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte();
//        var environmentBuilder = CreateTaxonomyEnvironment();
//        var testPerson = TestPersonBuilder.Create()
//            .WithCpr("1802970391")
//            .WithJobCenterAccess(gentofte);

//        await using var executor = await TestExecutor.Create(testPerson, environmentBuilder);

//        // Write
//        await executor.InTaxonomy().AsJobCenter(gentofte).ExpectErrorCode(ExceptionHelper.Code.NOT_AUTHORIZED, x => x.EscoStar.V1.CreateOccupation());

//        //Read
//        await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V1.CreateOccupation());

//        var requestV1 = await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V1.GetOccupations());
//        Assert.That(requestV1.ReturnValue.Occupations.Count, Is.GreaterThan(0));

//        var requestV2 = await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V2.GetOccupations());
//        Assert.That(requestV2.ReturnValue.Occupations.Count, Is.GreaterThan(0));
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_OccupationsAsUnknownOrganisation_ShouldNotAllowAccess()
//    {
//        // Arrange
//        var environmentBuilder = CreateTaxonomyEnvironment();

//        var testPerson = TestPersonBuilder.Create();

//        await using var executor = await TestExecutor.Create(testPerson, environmentBuilder);
//        const string unknownCaller = "12345"; // Organisation code that does not exist

//        // Act
//        var exceptionWrite = Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
//            await executor.InTaxonomy().AsJobCenter(unknownCaller).Call(x => x.EscoStar.V1.CreateOccupation()));
//        var exceptionRead = Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
//            await executor.InTaxonomy().AsJobCenter(unknownCaller).Call(x => x.EscoStar.V2.GetOccupations()));

//        // Assert
//        Assert.That(exceptionWrite, Is.Not.Null);
//        Assert.That(ExceptionHelper.Code.NOT_AUTHORIZED, Is.EqualTo(exceptionWrite?.ErrorCode));

//        Assert.That(exceptionRead, Is.Not.Null);
//        Assert.That(ExceptionHelper.Code.NOT_AUTHORIZED, Is.EqualTo(exceptionRead?.ErrorCode));
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_Occupation_updates_are_registered_in_JobSearch()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJobSearch();
//        var builder = TestPersonBuilder
//            .DataCatalog
//            .GetDagpengeModtager()
//            .WithDefaultCv();
//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
//        var testUri = await CreateOccupationThroughTaxonomy(executor);

//        // 1. Retrieve occupation from Taxonomy
//        var handle = await executor.InTaxonomy().AsStar().Call(x =>
//            x.EscoStar.V2.GetOccupation(testUri));

//        // 2. Create job application in JobSearch
//        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x =>
//            x.Joboenske.V1.CreateJoboensker(handle.ReturnValue.Occupation.ConceptUriDa));

//        // 3. Deactivate occupation in Taxonomy
//        var updateOccupationDto = new Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationDto(handle.ReturnValue.Occupation.AdditionalInformation,
//            handle.ReturnValue.Occupation.ConceptUriDa, handle.ReturnValue.Occupation.DescriptionDa,
//            EscoStarStatusCodeList.Inaktiv, handle.ReturnValue.Occupation.EscoStarType,
//            EuEscoStatusTypeCodeList.Opdateret, handle.ReturnValue.Occupation.PreferredLabelDa);

//        await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x =>
//            x.EscoStar.V2.UpdateOccupation(new Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationRequestDto(updateOccupationDto)));

//        // 4. Try to create another job application in JobSearch, but expect it to fail
//        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).ExpectErrorCode(
//            ExceptionHelper.Code.ConceptUriDaErUdloebet,
//            x => x.Joboenske.V1.CreateJoboensker(handle.ReturnValue.Occupation.ConceptUriDa));
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_AuthAccess_should_log_HttpRequest()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

//        var builder = TestPersonBuilder.NoTestPerson();

//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);

//        _ = await executor.InTaxonomy()
//            .AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.GetOccupations());

//        var authAccessLogs = await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, LogLevel.Information);

//        var requestLog = authAccessLogs.SingleOrDefault(req => req.Labels.MessageType == "RequestStart");
//        requestLog.Should().NotBeNull();
//        requestLog?.Url.Path.Should().Be("/v1/UserAccessScopes/domain/taxonomy/accessscopes");

//        var responseLog = authAccessLogs.SingleOrDefault(req => req.Labels.MessageType == "RequestEnd");
//        responseLog.Should().NotBeNull();
//        responseLog?.Url.Path.Should().Be("/v1/UserAccessScopes/domain/taxonomy/accessscopes");
//        responseLog?.Http.RequestId.Should().Be(requestLog?.Http.RequestId);
//        responseLog?.Metadata!.CorrelationId.Should().Be(requestLog?.Metadata!.CorrelationId);
//    }


//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_IdentityServer_should_log_HttpRequest()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
//        var builder = TestPersonBuilder.NoTestPerson();

//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
//        _ = await executor.InTaxonomy().AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.GetOccupations());

//        var idsLogs = await GetLogs(executor.Environment.IdentityServer.WebApi!, LogLevel.Information);

//        var requestLog = idsLogs.Find(req => req.EcsMessage?.HttpMethod == "GET"
//                                             && req.Url?.Path == "/.well-known/openid-configuration");

//        requestLog.Should().NotBeNull();

//        var responseLog = idsLogs.SingleOrDefault(le => le.Http?.RequestId == requestLog!.Http.RequestId
//            && !string.IsNullOrEmpty(le.Metadata?.CorrelationId)
//            && le.Metadata?.CorrelationId == requestLog.Metadata?.CorrelationId
//            && !string.IsNullOrEmpty(le.Labels.MessageType)
//            && le.Labels.MessageType == "RequestEnd"
//        );

//        responseLog.Should().NotBeNull();
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_should_log_HttpRequest()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
//        var builder = TestPersonBuilder.NoTestPerson();

//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);

//        _ = await executor.InTaxonomy()
//            .AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.GetOccupations());

//        var taxonomyLogs = await GetLogs(executor.Environment.Taxonomy.WebApi!, LogLevel.Information);
//        taxonomyLogs.Should().NotBeNull();

//        var requestLog = taxonomyLogs.SingleOrDefault(req => req.Event?.Action == "RequestResponseLog");
//        requestLog.Should().NotBeNull();
//        requestLog!.Url.Path.Should().Be("/v2/EscoStar/occupations");
//        requestLog!.Http.RequestMethod.Should().Be("GET");
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    [Ignore("TODO: Fix senere")]
//    public async Task Taxonomy_should_log_WebsUserAccess()
//    {
//        // ***** Arrange ***** 
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
//        var subjectSerialNumber = TestExecutor.ExtractGuid(Constants.StarClientCert.SubjectName);
//        var builder = TestPersonBuilder.Create();
//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
//        var conceptUriDaToTest = "TestConceptsUriDa";
//        _ = await CreateOccupation(executor, conceptUriDaToTest);

//        var updateOccupationDto = new Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationDto(
//            additionalInformation: "Version 1.0",
//            descriptionDa: "123",
//            escoStarStatus: EscoStarStatusCodeList.Inaktiv,
//            escoStarType: EscoStarTypeCodeList.IkkeDefineret,
//            preferredLabelDa: "Militært arbejde",
//            conceptUriDa: conceptUriDaToTest,
//            euescoStatusType: EuEscoStatusTypeCodeList.Opdateret
//        );

//        // ***** Act ***** 
//        _ = await executor.InTaxonomy()
//            .AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.UpdateOccupation(new Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.UpdateOccupationRequestDto(updateOccupationDto)));

//        // ***** Assert ***** 
//        var correlationIdCollector = (ICorrelationIdCollector)executor.ServiceProvider.GetService(typeof(ICorrelationIdCollector))!;
//        var latestCorrelationId = correlationIdCollector.GetLatestCorrelationId().ToString();

//        var apiGatewayLogs = await GetLogs(executor.Environment.ApiGateway.WebApi!, latestCorrelationId);
//        var taxonomyLogs = await GetLogs(executor.Environment.Taxonomy.WebApi!, latestCorrelationId);
//        var identityServiceLogs = await GetLogs(executor.Environment.IdentityServer.WebApi!, latestCorrelationId);
//        var authAccessLogs = await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, latestCorrelationId);

//        var allCorrelatedLogs = new List<EcsLogEntry>();
//        allCorrelatedLogs.AddRange(apiGatewayLogs);
//        allCorrelatedLogs.AddRange(taxonomyLogs);
//        allCorrelatedLogs.AddRange(identityServiceLogs);
//        allCorrelatedLogs.AddRange(authAccessLogs);

//        var logWithDataToInspect = allCorrelatedLogs.Find(l => l.EcsMessage?.ActiveOrganisation != null);
//        logWithDataToInspect.Should().NotBeNull();

//        var activeUserOrganisation = logWithDataToInspect!.EcsMessage!.ActiveOrganisation;
//        activeUserOrganisation.OrganisationType.Should().Be(5);
//        activeUserOrganisation.OrganisationCode.Should().Be("16");

//        var requestUserMetadata = logWithDataToInspect.EcsMessage.RequestUserMetadata;
//        requestUserMetadata.ActiveOrganisation.OrganisationType.Should().Be(5);
//        requestUserMetadata.ActiveOrganisation.OrganisationCode.Should().Be("16");
//        requestUserMetadata.UserStructure.UserFullName.Should().Be("identifier");
//        requestUserMetadata.UserStructure.UserIdentifier.Should().Be("fullname");
//        requestUserMetadata.UserStructure.UserType.Should().Be(2);

//        var logsWithCertificate = allCorrelatedLogs.Find(l => l.Labels.Certificate != null);
//        logsWithCertificate.Should().NotBeNull();
//        logsWithCertificate!.Labels.Certificate.Should().Contain($"SERIALNUMBER=UI:DK-O:G:{subjectSerialNumber}");

//        var logWithRequestBody = allCorrelatedLogs.Find(l => !string.IsNullOrEmpty(l.EcsMessage?.RequestBody));
//        logWithRequestBody.Should().NotBeNull();

//        var loggedRequestBody = JsonSerializer.Deserialize<TaxonomyRequestBody>(logWithRequestBody!.EcsMessage!.RequestBody!);
//        loggedRequestBody!.Occupation.ConceptUriDa.Should().Be(conceptUriDaToTest);
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_flow_should_have_same_CorrelationId_all_the_way()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

//        var builder = TestPersonBuilder.NoTestPerson();

//        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);
//        _ = await executor.InTaxonomy()
//            .AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.GetOccupations());

//        var correlationIdCollector = (ICorrelationIdCollector)executor.ServiceProvider.GetService(typeof(ICorrelationIdCollector))!;
//        var latestCorrelationId = correlationIdCollector.GetLatestCorrelationId().ToString();

//        Console.WriteLine($"GetLatestCorrelationId: {latestCorrelationId}");

//        await WriteLog(executor, executor.Environment.ApiGateway);
//        await WriteLog(executor, executor.Environment.Taxonomy);
//        await WriteLog(executor, executor.Environment.IdentityServer);
//        await WriteLog(executor, executor.Environment.AuthAccessEngine);

//        var apiGatewayLogs = await GetLogs(executor.Environment.ApiGateway.WebApi!, latestCorrelationId);
//        var taxonomyLogs = await GetLogs(executor.Environment.Taxonomy.WebApi!, latestCorrelationId);
//        var identityServiceLogs = await GetLogs(executor.Environment.IdentityServer.WebApi!, latestCorrelationId);
//        var authAccessLogs = await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, latestCorrelationId);

//        DisplayCorrelationIdsInLogs(apiGatewayLogs, "ApiGateway");
//        DisplayCorrelationIdsInLogs(taxonomyLogs, "Taxonomy");
//        DisplayCorrelationIdsInLogs(identityServiceLogs, "IdentityService");
//        DisplayCorrelationIdsInLogs(authAccessLogs, "AuthAccess");
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_ApiGateway_Idempotent_header_should_be_forwarded()
//    {
//        const string idempotentHeader = "1234563";
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();

//        var builder = TestPersonBuilder.NoTestPerson();

//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        
//        _ = await executor.InTaxonomy()
//            .AsStar(StarApplication.Taxonomy)
//            .Call(x => x.EscoStar.V2.GetOccupations(idempotentHeader));
//        var taxonomyLogs = await GetLogs(executor.Environment.Taxonomy.WebApi!, LogLevel.Information);

//        var requestLog = taxonomyLogs.SingleOrDefault(req => req.Event?.Action == "RequestResponseLog");
//        requestLog.Should().NotBeNull();
//        requestLog?.Url.Path.Should().Be("/v2/EscoStar/occupations");
//        requestLog?.Labels.IdempotentHeader.Should().Be(idempotentHeader);
//    }

//    [Test, Owner(Team.Jobsoegning)]
//    [JiraIssue("TODO")]
//    public async Task Taxonomy_should_log_userAccess_denied()
//    {
//        var environmentBuilder = CreateTaxonomyEnvironmentWithJsonLogs();
//        var builder = TestPersonBuilder.NoTestPerson();
        
//        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
//        await executor.InTaxonomy().AsCitizen().ExpectErrorCode(ExceptionHelper.Code.NOT_AUTHORIZED, x => x.EscoStar.V2.GetOccupations());

//        var identityLogs = (await GetLogs(executor.Environment.IdentityServer.WebApi!, LogLevel.Error))
//            .Where(l => l.Message.Contains("Status: 401")).ToList();
//        identityLogs.Should().NotBeEmpty("unauthorized should be logged in IdentityServerBackend");

//        const string errorMessage = "You are not authorized to execute the operation";
//        var authAccessLogs = (await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, LogLevel.Error))
//            .Where(l => l.EcsMessage?.ErrorMessage?.Contains(errorMessage) ?? false).ToList();
//        authAccessLogs.Should().NotBeEmpty("unauthorized should be logged in AuthAccessEngine");

//        var apiGatewayLogs = (await GetLogs(executor.Environment.ApiGateway.WebApi!, LogLevel.Error))
//            .Where(l => l.Message.Contains(errorMessage)).ToList();
//        apiGatewayLogs.Should().NotBeEmpty("unauthorized should be logged in ApiGateway");
//    }

//    private static async Task<List<EcsLogEntry>> GetLogs(WebApiContainer webApi, params LogLevel[] logLevels)
//    {
//        var logs = (await webApi.LogReader.ReadLogLines<EcsLogEntry>(logLevels))
//            .ToList();

//        logs.Should().NotBeNullOrEmpty($"Container {webApi.Name} should have some logs with these log levels: {string.Join(", ", logLevels)}");
//        return logs;
//    }

//    private static async Task<List<EcsLogEntry>> GetLogs(WebApiContainer webApi, string latestCorrelationId)
//    {
//        var logs = (await webApi.LogReader.ReadLogLines<EcsLogEntry>())
//            .Where(logEntry => logEntry.Metadata?.CorrelationId == latestCorrelationId)
//            .ToList();

//        logs.Should().NotBeNullOrEmpty();
//        return logs;
//    }

//    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironment()
//    {
//        return ContainerEnvironmentBuilderFactory.Create()
//            .WithTaxonomy();
//    }

//    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironmentWithJsonLogs()
//    {
//        var customizer = new ContainerEnvironmentCustomizations();
//        customizer.Add(ContainerEnvironmentName.All, ContainerEnvironmentCustomizers.FormatConsoleLoggingAsJson);
//        return ContainerEnvironmentBuilderFactory.Create(customizer)
//            .WithTaxonomy();
//    }

//    private static IContainerEnvironmentBuilder CreateTaxonomyEnvironmentWithJobSearch()
//    {
//        return ContainerEnvironmentBuilderFactory.Create()
//            .WithJobSearch()
//            .WithEksterneData()
//            .WithTaxonomy();
//    }

//    private static void DisplayCorrelationIdsInLogs(List<EcsLogEntry> logs, string name)
//    {
//        var correlationIds = logs
//            .DistinctBy(l => l.Metadata!.CorrelationId)
//            .Select(l => l.Metadata!.CorrelationId);

//        Console.WriteLine($"XCorrelationIds in ({name}): {string.Join(Environment.NewLine, correlationIds)}{Environment.NewLine}--------");
//    }

//    private static async Task WriteLog(TestExecutor executor, IWebApi webApi)
//    {
//        var logLines = await webApi.WebApi!.LogReader.ReadLogRaw();
//        var logText = string.Join(',', logLines);
//        var filename = $"{webApi.WebApi.Name}.log";
//        var dir = Path.Join(Path.GetTempPath(), "CorrelationIdTests");
//        Directory.CreateDirectory(dir);

//        var filePath = Path.Join(dir, filename);

//        await using var writer = File.CreateText(filePath);
//        await writer.WriteAsync("{\"logs\": [");
//        await writer.WriteAsync(logText);
//        await writer.WriteAsync("]}");

//        Console.WriteLine(filePath);
//    }

//    private static async Task<Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.OccupationDto> CreateOccupation(
//        TestExecutor testExecutor,
//        string conceptUriDa = "TestConceptsUriDa")
//    {
//        var occupationDto = GetV2OccupationDto(conceptUriDa);

//        var connectionString = testExecutor.Environment.Taxonomy.Database.GetConnectionString(true);

//        await using var conn = new SqlConnection(connectionString);
//        await using var cmd = conn.CreateCommand();
//        cmd.Parameters.Add(nameof(occupationDto.ConceptUriDa), SqlDbType.Char).Value = occupationDto.ConceptUriDa;
//        cmd.Parameters.Add(nameof(occupationDto.EscoStarStatus), SqlDbType.Int).Value = occupationDto.EscoStarStatus;
//        cmd.Parameters.Add(nameof(occupationDto.EscoStarType), SqlDbType.Int).Value = occupationDto.EscoStarType;
//        cmd.Parameters.Add(nameof(occupationDto.EuescoStatusType), SqlDbType.Int).Value = occupationDto.EuescoStatusType;

//        cmd.CommandText = @"
//INSERT INTO [Esco].[Occupation]
//(
//    ConceptUriDa,
//    EscoStarStatus,
//    EscoStarType,
//    ExternalVersionIdentifier,
//    MetadataJson,
//    EUESCOStatusType
//)
//VALUES
//(
//    @ConceptUriDa,
//    @EscoStarStatus,
//    @EscoStarType,
//    NEWID(),
//    '{}',
//    @EUESCOStatusType
//)";

//        conn.Open();
//        cmd.ExecuteNonQuery();

//        return occupationDto;
//    }

//    private static Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.OccupationDto GetV2OccupationDto(string conceptUriDa)
//    {
//        return new Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.OccupationDto(
//                    additionalInformation: "",
//                    aliases: Array.Empty<Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.AliasDto>(),
//                    conceptUriDa: conceptUriDa,
//                    conceptUriEu: "",
//                    definition: "",
//                    descriptionDa: "",
//                    descriptionEu: "",
//                    escoStarStatus: EscoStarStatusCodeList.Aktiv,
//                    escoStarType: EscoStarTypeCodeList.IkkeDefineret,
//                    escoStatus: "",
//                    euescoStatusType: EuEscoStatusTypeCodeList.Ny,
//                    iscoCode: "",
//                    iscoGroup: "",
//                    modifiedByEuDateTime: null,
//                    parentConceptUriDa: null,
//                    preferredLabelDa: "",
//                    preferredLabelEu: "",
//                    preferredLabelsForeign: Array.Empty<PreferredLabelForeignDto>(),
//                    regulatedProfessionNote: "",
//                    schemes: Array.Empty<Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar.SchemeDto>(),
//                    scopeNote: "",
//                    tags: Array.Empty<TagDto>(),
//                    validFrom: DateTime.Now.AddDays(-60),
//                    validTo: DateTime.Now.AddDays(60)
//                );
//    }

//    private static CreateOccupationDto GetV1CreateOccupationDto()
//    {
//        return new CreateOccupationDto(
//                    additionalInformation: "",
//                    descriptionDa: "beskrivelse",
//                    escoStarStatus: EscoStarStatusCodeList.Aktiv,
//                    escoStarType: EscoStarTypeCodeList.IkkeDefineret,
//                    iscoCode: "",
//                    iscoGroup: "3143", // ISCO88 Aircraft Pilots and Related Associate Professionals
//                    parentConceptUriDa: null,
//                    preferredLabelDa: "label"
//                );
//    }

//    private static async Task<string> CreateOccupationThroughTaxonomy(
//        TestExecutor testExecutor)
//    {
//        var createOccupationDto = GetV1CreateOccupationDto();
//        var createResponse = await testExecutor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V1.CreateOccupation(new CreateOccupationRequestDto(createOccupationDto)));
//        var createAliasDto = new CreateAliasDto(
//            alternativeLabelDa: "Helikopterpilot",
//            conceptUriDa: createResponse.ReturnValue.ConceptUriDa,
//            escoStarStatus: EscoStarStatusCodeList.Aktiv,
//            originConceptUriEu: "",
//            relationType: EscoStarAliasRelationTypeCodeList.IngenRelation);
//        await testExecutor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V1.CreateAlias(new CreateAliasRequestDto(createAliasDto)));
//        return createResponse.ReturnValue.ConceptUriDa;
//    }
//}

//public class TaxonomyRequestBody
//{
//    [JsonPropertyName("occupation")]
//    public TaxonomyOccupation Occupation { get; set; }
//}

//public class TaxonomyOccupation
//{
//    [JsonPropertyName("additionalInformation")]
//    public string? AdditionalInformation { get; set; }

//    [JsonPropertyName("conceptUriDa")]
//    public string? ConceptUriDa { get; set; }

//    [JsonPropertyName("descriptionDa")]
//    public string? DescriptionDa { get; set; }

//    [JsonPropertyName("escoStarStatus")]
//    public int EscoStarStatus { get; set; }

//    [JsonPropertyName("escoStarType")]
//    public int EscoStarType { get; set; }

//    [JsonPropertyName("euescoStatusType")]
//    public int EuescoStatusType { get; set; }

//    [JsonPropertyName("preferredLabelDa")]
//    public string? PreferredLabelDa { get; set; }
//}
