using Newtonsoft.Json.Linq;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Borgerkommunikation.CodeLists;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.Kontaktforloeb.ClientApi.V1.Indkaldelse;
using Star.Kontaktforloeb.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.Underretning;
using Star.Ydelsesudstilling.ClientApi.V1.Dagpenge;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.Events.Dagpenge.V1.WebServiceMessageBody;
using ChangeTypeCodeList = Star.Foundation.Framework.CodeListEnums.ChangeTypeCodeList;
using ClientSystemTypeCodeListKontaktforloeb = Star.Kontaktforloeb.ClientApi.Shared.ClientSystemTypeCodeList;
using DeltagerrolleTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.DeltagerrolleTypeCodeList;
using IdentificationTypeCodeList = Star.Foundation.Framework.CodeListEnums.IdentificationTypeCodeList;
using MoedeGruppeTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.MoedeGruppeTypeCodeList;
using SamtaleformTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.SamtaleformTypeCodeList;
using SamtaleTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.SamtaleTypeCodeList;
using EntityTypeCodeList = Star.EksternKommunikation.ClientApi.Shared.EntityTypeCodeList;
using OrganisationTypeCodeList = Star.EksternKommunikation.ClientApi.Shared.OrganisationTypeCodeList;

namespace Star.CrossDomainTest.Tests.DFDG.EksternKommunikation;

internal class WebserviceBeskederTest
{
    [Test]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_UnemploymentFundSubscription_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

        const Star.EksternKommunikation.CodeLists.EntityTypeCodeList entityType = Star.EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(entityType, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, baseUrl);
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(entityType, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, "/webhook");
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_JobcenterSubscriptionSetupWithServices_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager(jobCenter: jobcenterId, municipality: "530");

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            var handle = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, handle.ReturnValue);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            List<SyncAbonnementDto> subscriptions = new List<SyncAbonnementDto>
            {
                new (entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequest4 = new SyncAbonnementRequestDto(subscriptions, handle.ReturnValue);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequest4));

            // Act
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_WithKnownCertificate_ExpectWsmMetadataToContainSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();
        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Assign the certifcate used in CrossDomainTests as belonging to the client system 'EdoraJobTech'
            var clientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.EdoraJobTech;
            await executor.InEksternKommunikation().StoreClientSystemCertificate(Constants.StarClientCert.SubjectName, clientSystemType);

            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                var wsm = JsonSerializer.Deserialize<WebServiceMessageModel>(x.Requests.Single().Request.Body)!;
                wsm.Metadata!.Oprindelse!.SystemId.Should().Be((int)clientSystemType);
                wsm.Metadata!.Oprindelse.Systemnavn.Should().Be(clientSystemType.ToString());
            });
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_WithUnknownCertificate_ExpectWsmMetadataToContainDefaultSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder
            .Create()
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);



        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                var wsm = JsonSerializer.Deserialize<WebServiceMessageModel>(x.Requests.Single().Request.Body)!;
                var defaultClientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.Andet;
                wsm.Metadata!.Oprindelse!.SystemId.Should().Be((int)defaultClientSystemType);
                wsm.Metadata.Oprindelse.Systemnavn.Should().Be(defaultClientSystemType.ToString());
            });
        }
    }

    [Test]
    [JiraIssue("TODO")]
    // [TestCaseNumber(49557)]
    public async Task ReceivedWebServiceMessage_JobcenterSubscription_Expect_NuphUddybendeSpoergsmaal_And_NuphUddybendeSvar()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithVisiteringOgStatus()
            .WithMockServerWebHook("Success") //webhook index [0]
            .WithMockServerWebHook("Success"); //webhook index [1]


        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType0 = EntityTypeCodeList.NuphUddybendeSpoergsmaal;
        const EntityTypeCodeList entityType1 = EntityTypeCodeList.NuphUddybendeSvar;
        const string systemName0 = "System 0";
        const string systemName1 = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(jobCenter: jobcenterId, municipality: "530");

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl0 = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            string baseUrl1 = executor.Environment.Webhooks[1].ToDockerHttpEndpoint();

            var createRequestSystem0 = new CreateAbonnerendeSystemRequestDto(baseUrl0, clientSystem, systemName0);
            Guid systemIdentifier0 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem0))).ReturnValue;

            var createRequestSystem1 = new CreateAbonnerendeSystemRequestDto(baseUrl1, clientSystem, systemName1);
            Guid systemIdentifier1 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem1))).ReturnValue;

            var createRequestTilladtSystemAbonnement0 = new CreateTilladtSystemAbonnementRequestDto(entityType0, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier0);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement0));

            var createRequestTilladtSystemAbonnement1 = new CreateTilladtSystemAbonnementRequestDto(entityType1, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier1);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement1));

            List<SyncAbonnementDto> subscriptions0 = new List<SyncAbonnementDto>
            {
                new SyncAbonnementDto(entityType0, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequestAbonnement0 = new SyncAbonnementRequestDto(subscriptions0, systemIdentifier0);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement0));

            List<SyncAbonnementDto> subscriptions1 = new List<SyncAbonnementDto>
            {
                new SyncAbonnementDto(entityType1, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequestAbonnement1 = new SyncAbonnementRequestDto(subscriptions1, systemIdentifier1);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement1));

            var createUnderretningRequestDto = new CreateUnderretningRequestDto(null, DateTime.Today, null, "Underretning i Tværgående test", null, Star.VisiteringOgStatus.ClientApi.Shared.NUPHTypeCodeList.AfslagEllerOphoerPaaHenvistJob);
            var handle = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateUnderretning(createUnderretningRequestDto));

            // Act
            var createForespoergselPaaYderligereOplysningRequestDto = new CreateForespoergselPaaYderligereOplysningRequestDto("Jeg har et spørgsmål", handle.ReturnValue.UnderretningIdentifier, null);
            await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateForespoergselPaaYderligereOplysning(createForespoergselPaaYderligereOplysningRequestDto));

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[1]).Verify(x =>
            {
                x.Requests.Count.Should().Be(0);
            });

            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });

            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).ClearRequestLog();

            // Act
            var createSvarPaaYderligereOplysningRequestDto = new CreateSvarPaaYderligereOplysningRequestDto("Svar på spørgsmål", handle.ReturnValue.UnderretningIdentifier, null);
            await executor.InVisiteringOgStatus().AsUnemploymentFund().Call(x => x.Underretning.V1.CreateSvarPaaYderligereOplysning(createSvarPaaYderligereOplysningRequestDto));

            // Assert            
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(0);
            });

            await executor.InCustomMockServer(executor.Environment.Webhooks[1]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    [JiraIssue("TODO")]
    // [TestCaseNumber(70811)]
    public async Task ReceivedWebServiceMessage_JobcenterSubscription_Expect_Indkaldelse()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithKontaktforloeb()
            .WithMockServerWebHook("Success"); //webhook index [0]

        const string jobcenterId = "53000";
        const string systemName = "System 0";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(jobCenter: jobcenterId, municipality: "530");

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            var createRequestSystem = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem))).ReturnValue;

            await CreateJobcenterSubscription(jobcenterId, EntityTypeCodeList.Indkaldelse, executor, systemIdentifier);

            // Act
            Guid indkaldelseId = await CreateIndkaldelse(executor);

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                JObject bodyJson = JObject.Parse(x.Requests.Single().Request.Body);
                Assert.AreEqual((int)IndkaldelseshaendelseTypeCodeList.IndkaldelsesoprettelseellerOpdatering, (int)bodyJson["Body"]["Indkaldelsehaendelsestype"]);

                AssertMetadataInIndkaldelseWsbSentToJobcenter(executor, bodyJson, jobcenterId, indkaldelseId, ChangeTypeCodeList.Create);
            });

            // Arrange
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).ClearRequestLog();

            // Act
            await executor.InKontaktforloeb().AsJobCenter().Call(x => x.Indkaldelse.V1.DeleteIndkaldelse(indkaldelseId, Star.Kontaktforloeb.ClientApi.Shared.AflysningsaarsagTypeCodeList.MyndighedAflyserSamtalen, "Møde ønskes ikke"));

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                JObject bodyJson = JObject.Parse(x.Requests.Single().Request.Body);
                Assert.AreEqual((int)IndkaldelseshaendelseTypeCodeList.Aflyst, (int)bodyJson["Body"]["Indkaldelsehaendelsestype"]);

                AssertMetadataInIndkaldelseWsbSentToJobcenter(executor, bodyJson, jobcenterId, indkaldelseId, ChangeTypeCodeList.Delete);
            });
        }
    }

    //TODO: Verify when docker images are ready!
    [Test]
    public async Task ReceivedWebServiceMessage_UnemploymentFundSubscription_YdelsesudstillingCreateDagpenge_ExpectDagpengeAendretWSB()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithYdelsesudstilling()
            .WithMockServerWebHook("Success"); //webhook index [0]

        const string formerUnemploymentFund = "53";
        const string currentUnemploymentFund = "42";
        
        const string systemName = "System 0";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.Create()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("53", new DateTime(2023, 1, 1), DateTime.Today.AddDays(-50))
                .WithUnemploymentFund("42", DateTime.Today.AddDays(-50))
                .InBorgerkommunikation(x => x.WithMasterData(true, PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister));

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            var createRequestSystem = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem))).ReturnValue;

            await CreateUnemploymentFundSubscription(currentUnemploymentFund, EntityTypeCodeList.DagpengeindberetningAendret, executor, systemIdentifier);

            // Act
            const string paymentYearMonth = "2023-05";
            Guid dagpengeId = await CreateDagpenge(executor, formerUnemploymentFund, paymentYearMonth);

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                JObject requestBodyJson = JObject.Parse(x.Requests.Single().Request.Body);
                var wsbBody = JsonSerializer.Deserialize<FleurChangesWebServiceMessageBody>(requestBodyJson["Body"]!.ToString());
                
                Assert.IsNotNull(wsbBody);

                Assert.IsNotNull(wsbBody!.DagpengeindberetningAendring);
                Assert.AreEqual(paymentYearMonth, wsbBody.DagpengeindberetningAendring.MaanedMedAendringer);

                Assert.IsNull(wsbBody.SupplerendeDagpengeugeAendring);

                AssertMetadata(executor, requestBodyJson, OrganisationTypeCodeList.AKasse, formerUnemploymentFund, ChangeTypeCodeList.Update);
            });
        }
    }

    //TODO: Verify when docker images are ready!
    [Test]
    public async Task ReceivedWebServiceMessage_UnemploymentFundSubscription_YdelsesudstillingCreateUgerMedSupplerendeDagpenge_ExpectDagpengeAendretWSB()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithYdelsesudstilling()
            .WithMockServerWebHook("Success"); //webhook index [0]

        const string formerUnemploymentFund = "53";
        const string currentUnemploymentFund = "42";

        const string systemName = "System 0";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.Create()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("53", new DateTime(2023, 1, 1), DateTime.Today.AddDays(-50))
                .WithUnemploymentFund("42", DateTime.Today.AddDays(-50))
                .InBorgerkommunikation(x => x.WithMasterData(true, PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister));

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            var createRequestSystem = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem))).ReturnValue;

            await CreateUnemploymentFundSubscription(currentUnemploymentFund, EntityTypeCodeList.DagpengeindberetningAendret, executor, systemIdentifier);

            // Act
            const int startWeek = 202301;
            const int endWeek = 202307;
            Guid dagpengeId = await CreateUgerMedSupplerendeDagpenge(executor, formerUnemploymentFund, startWeek, endWeek);

            // Assert
            await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                JObject requestBodyJson = JObject.Parse(x.Requests.Single().Request.Body);
                var wsbBody = JsonSerializer.Deserialize<FleurChangesWebServiceMessageBody>(requestBodyJson["Body"]!.ToString());

                Assert.IsNotNull(wsbBody);

                Assert.IsNotNull(wsbBody!.SupplerendeDagpengeugeAendring);
                Assert.AreEqual(startWeek, wsbBody.SupplerendeDagpengeugeAendring.FoersteAendringsuge);
                Assert.AreEqual(endWeek, wsbBody.SupplerendeDagpengeugeAendring.SidsteAendringsuge);
                
                Assert.IsNull(wsbBody.DagpengeindberetningAendring);

                AssertMetadata(executor, requestBodyJson, OrganisationTypeCodeList.AKasse, formerUnemploymentFund, ChangeTypeCodeList.Update);
            });
        }
    }

    private static void AssertMetadataInIndkaldelseWsbSentToJobcenter(TestExecutor executor, JObject bodyJson, string jobcenterId, Guid indkaldelseId, ChangeTypeCodeList changetype)
    {
        AssertMetadata(executor, bodyJson, OrganisationTypeCodeList.JobCenter, jobcenterId, changetype, indkaldelseId);
    }

    private static void AssertMetadata(TestExecutor executor, JObject bodyJson, OrganisationTypeCodeList organisationType, string organisationCode, ChangeTypeCodeList changetype, Guid externalIdentifier = default)
    {
        JObject metadataJson = (JObject)bodyJson["Metadata"];
        Assert.AreEqual((int)organisationType, (int)metadataJson["Oprindelse"]["RegistrerendeMyndighed"]["OrganisationType"]);
        Assert.AreEqual(organisationCode, metadataJson["Oprindelse"]["RegistrerendeMyndighed"]["OrganisationKode"].ToString());
        Assert.AreEqual((int)ClientSystemTypeCodeList.Andet, (int)metadataJson["Oprindelse"]["SystemId"]);
        Assert.AreEqual(ClientSystemTypeCodeList.Andet.ToString(), metadataJson["Oprindelse"]["Systemnavn"].ToString());
        Assert.AreEqual((int)EntityTypeCodeList.Indkaldelse, (int)metadataJson["EntitetstypeId"]);
        Assert.AreEqual(EntityTypeCodeList.Indkaldelse.ToString(), metadataJson["EntitetstypeNavn"].ToString());
        Assert.AreEqual(externalIdentifier, new Guid(metadataJson["EksternIdentifier"].ToString()));
        Assert.AreEqual(executor.TestPerson.CivilRegistrationIdentifier, metadataJson["Identifikation"].ToString());
        Assert.AreEqual((int)IdentificationTypeCodeList.CPR, (int)metadataJson["IdentifikationstypeId"]);
        Assert.AreEqual(IdentificationTypeCodeList.CPR.ToString(), metadataJson["IdentifikationstypeNavn"].ToString());
        Assert.AreEqual((int)changetype, (int)metadataJson["AendringstypeId"]);
        Assert.AreEqual(changetype.ToString(), metadataJson["AendringstypeNavn"].ToString());
    }

    private static async Task<Guid> CreateIndkaldelse(TestExecutor executor)
    {
        var afholdendeSagsbehandler = new SagsbehandlerDto("Efternavn", "eksterntId", "Fornavne", "Mellemnavn");
        var kontaktinformationDto = new KontaktinformationDto(false, "", "12345678");
        var adresseDto = new AdresseDto("Bynavn", "3", "123", "DK", "2800", "th", "Fuglevej");
        var moedeLokationDto = new MoedeLokationDto(adresseDto, "Rundt om hjørnet");
        List<MyndighedsdeltagerDto> myndighedsdeltagere = new()
            {
                new MyndighedsdeltagerDto(null, null, Guid.NewGuid(), DeltagerrolleTypeCodeList.Sundhedskoordinator, "EksterntId", "test@test.dk", "Coach",
                false, "Bodil", "12345678")
            };
        var createIndkaldelseRequestDto = new CreateIndkaldelseRequestDto(afholdendeSagsbehandler, false, null, ClientSystemTypeCodeListKontaktforloeb.DFDG, Guid.NewGuid(),
            kontaktinformationDto, "Beskrivelse af møde om job", MoedeGruppeTypeCodeList.IndividueltMoede, moedeLokationDto,
            DateTime.Today.AddDays(20).AddHours(10), DateTime.Today.AddDays(20).AddHours(9), "Møde om job", null, myndighedsdeltagere, null,
            false, SamtaleformTypeCodeList.DigitaltMoede, SamtaleTypeCodeList.JobSamtale, false, false);
        Guid indkaldelseId = (await executor.InKontaktforloeb().AsJobCenter().Call(x => x.Indkaldelse.V1.CreateIndkaldelse(createIndkaldelseRequestDto))).ReturnValue;
        return indkaldelseId;
    }

    private static async Task<Guid> CreateDagpenge(TestExecutor executor, string unemploymentFundCode, string paymentYearMonth)
    {
        List<DagMedBelaegningDto> dageMedBelaegningMaxData = new()
        {
            new DagMedBelaegningDto(new DateTime(2023, 5, 2), new List<TimebelaegningDto>() { new TimebelaegningDto(dagpengebelaegningType: DagpengebelaegningTypeCodeList.BelaegningFritidsbeskaeftigelseMedFradrag, timeantal: 33.5) })
        };

        CreateDagpengeRequestDto createDagpengeRequestDto = new(
                dageMedBelaegning: dageMedBelaegningMaxData,
                dagpengeId: Guid.NewGuid(),
                forbrugteDagpengetimer: 110.0,
                forsikringsgrad: ForsikringsgradTypeCodeList.Heltidsforsikret,
                fradragForUdbetaltElevloen: 5600.45,
                karantaenetimer: 25.0,
                primoMaanedssats: 12.900,
                timerFrivilligtUloennetArbejde: 45.8,
                udbetalingsmaaned: paymentYearMonth,
                udbetalteTimerPrimoSats: 74.0,
                udbetalteTimerUltimoSats: 70.5,
                ultimoMaanedssats: 11500.70);

        Guid dagpengeId = (await executor.InYdelsesudstilling().AsUnemploymentFund(unemploymentFundCode).Call(x => x.Dagpenge.V1.CreateDagpenge(createDagpengeRequestDto))).ReturnValue;
        return dagpengeId;

    }

    private static async Task<Guid> CreateUgerMedSupplerendeDagpenge(TestExecutor executor, string unemploymentFundCode, int startWeek, int endWeek)
    {
        CreateUgerMedSupplerendeDagpengeRequestDto createUgerMedSupplerendeDagpengeRequestDto = new(
            slutRapporteringsuge: endWeek.ToString(),
            startRapporteringsuge: startWeek.ToString(),
            ugerMedSupplerendeDagpenge: new[] { new UgerMedSupplerendeDagpengeDto(ugeMedSupplerendeDagpenge: startWeek.ToString()), new UgerMedSupplerendeDagpengeDto(ugeMedSupplerendeDagpenge: endWeek.ToString()) });
            
        Guid dagpengeId = (await executor.InYdelsesudstilling().AsUnemploymentFund(unemploymentFundCode).Call(x => x.Dagpenge.V1.CreateUgerMedSupplerendeDagpenge(createUgerMedSupplerendeDagpengeRequestDto))).ReturnValue;
        return dagpengeId;
    }

    private static Task CreateJobcenterSubscription(string jobcenterId, EntityTypeCodeList entityType, TestExecutor executor, Guid systemIdentifier)
    {
        return CreateSubscription(OrganisationTypeCodeList.JobCenter, jobcenterId, entityType, executor, systemIdentifier);
    }

    private static Task CreateUnemploymentFundSubscription(string unemploymendFundCode, EntityTypeCodeList entityType, TestExecutor executor, Guid systemIdentifier)
    {
        return CreateSubscription(OrganisationTypeCodeList.AKasse, unemploymendFundCode, entityType, executor, systemIdentifier);
    }

    private static async Task CreateSubscription(OrganisationTypeCodeList organisationType, string organisationCode, EntityTypeCodeList entityType, TestExecutor executor, Guid systemIdentifier)
    {
        var createRequestTilladtSystemAbonnement = new CreateTilladtSystemAbonnementRequestDto(entityType, organisationCode, organisationType, systemIdentifier);
        await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement));

        List<SyncAbonnementDto> subscriptions = new List<SyncAbonnementDto>
            {
                new SyncAbonnementDto(entityType, organisationCode, organisationType, null, DateTime.Today, "/webhook")
            };
        var createRequestAbonnement = new SyncAbonnementRequestDto(subscriptions, systemIdentifier);
        await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement));
    }

    private static async Task TriggerWebhookInvocation(TestExecutor executor, string baseUrl, string webhook)
    {
        const Star.EksternKommunikation.CodeLists.EntityTypeCodeList externalMessageTypeId = Star.EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";

        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(externalMessageTypeId, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, baseUrl);
        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(externalMessageTypeId, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, webhook);

        await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
        await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithJobSearch()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithJobSearch()
            .WithEksternKommunikation()
            .WithMockServerWebHook("Success");
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithKontaktforloeb()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithKontaktforloeb()
            .WithEksternKommunikation();
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithVisiteringOgStatus()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithVisiteringOgStatus()
            .WithEksternKommunikation();
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithYdelsesudstilling()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithYdelsesudstilling()
            .WithEksternKommunikation();
    }

    // For now this is just a minimal representation of a WSM, only including
    // properties that are relevant for the tests. In the future, this might
    // code-generated from the published JSON-schema(s) of EksternKommunikation.
    private class WebServiceMessageModel
    {
        public WebServiceMessageHeaderModel? Metadata { get; set; }
    }

    private class WebServiceMessageHeaderModel
    {
        public WebServiceMessageHeaderOriginModel? Oprindelse { get; set; }
    }

    private class WebServiceMessageHeaderOriginModel
    {
        public int SystemId { get; set; }
        public string? Systemnavn { get; set; }
    }
}