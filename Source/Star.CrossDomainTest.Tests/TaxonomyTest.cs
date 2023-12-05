using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Star.AuthAccessEngine.CodeLists;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using OrganisationTypeCodeList = Star.Foundation.Framework.CodeListEnums.OrganisationTypeCodeList;

namespace Star.CrossDomainTest.Tests;

public class TaxonomyTest
{
    [Test]
    [Ignore("Waiting for a startup bug in auth access engine to be fixed")]
    public async Task CallTaxonomyAdmin()
    {
        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithIdentityServerDb().WithIdentityServer()
            .WithAuthAccessDb().WithAuthAccess()
            .WithApiGateway()
            .WithTaxonomyDb().WithTaxonomyWebApi().WithTaxonomyAdmin();

        var builder = TestPersonBuilder.NoTestPerson();

        await using var executor = await TestExecutor.Create(builder, environmentBuilder);
        await CreateIdentity(executor.Environment);
        var x = "breakpoint mig";
    }

    [Test]
    public async Task Taxonomy_OccupationsAsJobcenter_ShouldAllowReadNotWrite()
    {
        // Arrange
        const string subjectSerialNumber = "cfd06518-68a0-4f9f-8129-fca8064ad2e5"; // subject:SerialNumber for "Modernisering funktionscertifikat.pfx"

        var environmentBuilder = CreateTaxonomyEnvironment();

        var testPerson = TestPersonBuilder.Create()
            .InAuthAccessEngine(x => x.CreateSystem2SystemIdentity(subjectSerialNumber)
                .WithAccessScope(AccessScopeCodeList.TaxonomyStarOnlyWrite, OrganisationTypeCodeList.STAR,
                    Convert.ToString((int)StarApplication.Taxonomy))
                .WithAccessAsJobcenter(AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte()));

        await using var executor = await TestExecutor.Create(testPerson, environmentBuilder);
        // Act
        await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V1.CreateOccupation());

        var gentofte = AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte();

        var exception = Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
            await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V1.CreateOccupation()));
        Assert.NotNull(exception);
        Assert.AreEqual(4575, exception?.ErrorCode);

        var request = await executor.InTaxonomy().AsJobCenter(gentofte).Call(x => x.EscoStar.V2.GetOccupations());

        // Assert
        Assert.Greater(request.ReturnValue.Occupations.Count, 0);
    }

    [Test]
    public async Task Taxonomy_OccupationsAsUnknownOrganisation_ShouldNotAllowAccess()
    {
        // Arrange
        const string subjectSerialNumber = "cfd06518-68a0-4f9f-8129-fca8064ad2e5"; // subject:SerialNumber for "Modernisering funktionscertifikat.pfx"

        var environmentBuilder = CreateTaxonomyEnvironment();

        var testPerson = TestPersonBuilder.Create()
            .InAuthAccessEngine(x => x.CreateSystem2SystemIdentity(subjectSerialNumber)
                .WithAccessScope(AccessScopeCodeList.TaxonomyStarOnlyWrite, OrganisationTypeCodeList.STAR,
                    Convert.ToString((int)StarApplication.Taxonomy))
                .WithAccessAsJobcenter(AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte()));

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
    public async Task Taxonomy_AuthAccess_should_log_HttpRequest()
    {
        var environmentBuilder = CreateTaxonomyEnvironment();

        var builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            var subjectSerialNumber = GetSubjectSerialNumber(Star.CrossDomainTest.Infrastructure.Constants.StarClientCert.SubjectName);
            await CreateIdentity(executor.Environment, subjectSerialNumber: subjectSerialNumber);

            _ = await executor.InTaxonomy()
                .AsStar(StarApplication.Taxonomy)
                .Call(x => x.EscoStar.V2.GetOccupations());

            var authAccessLogs =
                (await executor.Environment.AuthAccess.WebApi!.LogFileReader.ReadLogLines<EcsLogEntry>(LogLevel.Information,
                    LogLevel.Information)).ToList();
            authAccessLogs.Should().NotBeNull();

            var requestLog = authAccessLogs.SingleOrDefault(req => req.Metadata.EventId.Name == "RequestLog");
            requestLog.Should().NotBeNull();
            requestLog?.Url.Path.Should().Be("/v1/WebServiceUserRead/domain/taxonomy/accessscopes");

            var responseLog = authAccessLogs.SingleOrDefault(req => req.Metadata.EventId.Name == "ResponseLog");
            responseLog.Should().NotBeNull();
            responseLog?.Url.Path.Should().Be("/v1/WebServiceUserRead/domain/taxonomy/accessscopes");
            responseLog?.Http.RequestId.Should().Be(requestLog?.Http.RequestId);
            responseLog?.Labels.CorrelationId.Should().Be(requestLog?.Labels.CorrelationId);
        }


        [Test]
        public async Task Taxonomy_IdentityServer_should_log_HttpRequest()
        {
            var environmentBuilder = CreateTaxonomyEnvironment();

            var builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var subjectSerialNumber = GetSubjectSerialNumber(Star.CrossDomainTest.Infrastructure.Constants.StarClientCert.SubjectName);
                await CreateIdentity(executor.Environment, subjectSerialNumber: subjectSerialNumber);

                _ = await executor.InTaxonomy().AsStar(StarApplication.Taxonomy).Call(x => x.EscoStar.V2.GetOccupations());

                var idsLogs =
                    (await executor.Environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines<EcsLogEntry>(
                        LogLevel.Information)).ToList();
                idsLogs.Should().NotBeNull();

                var requestLog = idsLogs.Find(req => req.Http?.RequestMethod == "GET"
                                                     && req.Url?.Path == "/.well-known/openid-configuration");

                requestLog.Should().NotBeNull();

                var responseLog = idsLogs.SingleOrDefault(req => req.Metadata?.EventId?.Name == "ResponseLog"
                                                                 && req.Log.Logger ==
                                                                 "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware"
                                                                 && req.Http.RequestId == requestLog!.Http.RequestId);
                responseLog.Should().NotBeNull();
                responseLog?.Labels.CorrelationId.Should().Be(requestLog?.Labels.CorrelationId);
            }

            [Test]
            public async Task Taxonomy_should_log_HttpRequest()
            {
                var environmentBuilder = CreateTaxonomyEnvironment();

                var builder = TestPersonBuilder.NoTestPerson();

                await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
                {
                    var subjectSerialNumber = GetSubjectSerialNumber(Star.CrossDomainTest.Infrastructure.Constants.StarClientCert.SubjectName);
                    await CreateIdentity(executor.Environment, subjectSerialNumber: subjectSerialNumber);

                    _ = await executor.InTaxonomy()
                        .AsStar(StarApplication.Taxonomy)
                        .Call(x => x.EscoStar.V2.GetOccupations());

                    var taxonomyLogs =
                        (await executor.Environment.Taxonomy.WebApi!.LogFileReader.ReadLogLines<EcsLogEntry>(
                            LogLevel.Information)).ToList();
                    taxonomyLogs.Should().NotBeNull();

                    var requestLog = taxonomyLogs.SingleOrDefault(req => req.Metadata.EventId.Name == "RequestLog");
                    requestLog.Should().NotBeNull();
                    requestLog?.Url.Path.Should().Be("/v2/EscoStar/occupations");

                    var responseLog = taxonomyLogs.SingleOrDefault(req => req.Metadata.EventId.Name == "ResponseLog");
                    responseLog.Should().NotBeNull();
                    responseLog?.Url.Path.Should().Be("/v2/EscoStar/occupations");
                    responseLog?.Http.RequestId.Should().Be(requestLog?.Http.RequestId);
                    responseLog?.Labels.CorrelationId.Should().Be(requestLog?.Labels.CorrelationId);
                }

                [Test]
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

                    var allLogs = (await executor.Environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines()).ToList();
                    var allLogsJSon = LogLinesToJSon(allLogs);

                    var logs = (await executor.Environment.IdentityServer.WebApi!.LogFileReader.ReadLogLines<EcsLogEntry>())
                        .ToList();
                    logs.Should().NotBeNull();
                }

                private static string LogLinesToJSon(IEnumerable<string> logLines)
                {
                    return $$"""{ "logs": [ {{string.Join(Environment.NewLine, logLines)}} ] }""";
                }

                private static IContainerEnvironmentBuilder CreateTaxonomyEnvironment()
                {
                    var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
                        .WithTaxonomyDb()
                        .WithIdentityServerDb()
                        .WithAuthAccessDb()
                        .WithRabbitMq()
                        .WithIdentityServerDbSeeder()
                        .WithIdentityServer()
                        .WithAuthAccess()
                        .WithApiGateway()
                        .WithTaxonomyWebApi();
                    return environmentBuilder;
                }


                private static async Task CreateIdentity(IContainerEnvironment environment,
                    string displayName = "Test-user-001",
                    string subjectSerialNumber =
                        "cfd06518-68a0-4f9f-8129-fca8064ad2e5", // subject:SerialNumber for "Modernisering funktionscertifikat.pfx"
                    int organisationId = 44)
                {
                    ArgumentNullException.ThrowIfNull(environment.AuthAccess.Database);

                    var connectionString = environment.AuthAccess.Database.GetConnectionString(true);

                    await using var conn = new SqlConnection(connectionString);
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandText = $$"""
                            
                                                DECLARE @IdentityId INT;
                            
                                                INSERT INTO[AuthAccessEngine].[Identity]
                                                    ([DisplayName], [Active], [LastLogon], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                                                VALUES
                                                    ('{{displayName}}', 1, GETDATE(), GETDATE(), GETDATE(), NEWID(), '{}');
                                                SET @IdentityId = SCOPE_IDENTITY();
                            
                            
                                                INSERT INTO[AuthAccessEngine].[IdentityKey]
                                                    ([IdentityId], [IdentityTypeId], [KeyValue], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                                                VALUES
                                                    (@IdentityId, 1, '{{subjectSerialNumber}}', GETDATE(), GETDATE(), NEWID(), '{}');
                            
                                                INSERT INTO[AuthAccessEngine].[UserOrganisation]
                                                    ([OrganisationId], [IdentityId], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])
                                                VALUES
                                                    ({{organisationId}}, @IdentityId, GETDATE(), GETDATE(), NEWID(), '{}');
                                            
                            """;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }


                private static string GetSubjectSerialNumber(string subjectSerialNumberValue)
                {
                    var subjectSerialNumberGuid = Regex.Match(subjectSerialNumberValue, @"G\:([^:]+)");

                    return subjectSerialNumberGuid.Groups[1].Value;
                }

                public static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
                {
                    return ContainerEnvironmentBuilderFactory.Create()
                        .WithProfileData()
                        .WithStagingDwh()
                        .WithRabbitMq()
                        .WithJobSearchDb()
                        .WithJobSearchWebApi();
                }

                private static string ToIndenIdentityServertedJSon<TEntity>(TEntity infoLogs)
                {
                    return JsonSerializer.Serialize(infoLogs, new JsonSerializerOptions { WriteIndented = true });
                }
            }