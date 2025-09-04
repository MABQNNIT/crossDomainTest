#pragma warning disable CS8602
using Newtonsoft.Json.Linq;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.Kontaktforloeb.ClientApi.V1.Indkaldelse;
using Star.Kontaktforloeb.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.Underretning;
using ChangeTypeCodeList = Star.Foundation.Framework.CodeListEnums.ChangeTypeCodeList;
using ClientSystemTypeCodeListKontaktforloeb = Star.Kontaktforloeb.ClientApi.Shared.ClientSystemTypeCodeList;
using DeltagerrolleTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.DeltagerrolleTypeCodeList;
using EntityTypeCodeList = Star.EksternKommunikation.ClientApi.Shared.EntityTypeCodeList;
using IdentificationTypeCodeList = Star.Foundation.Framework.CodeListEnums.IdentificationTypeCodeList;
using MoedeGruppeTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.MoedeGruppeTypeCodeList;
using SamtaleformTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.SamtaleformTypeCodeList;
using SamtaleTypeCodeList = Star.Kontaktforloeb.ClientApi.Shared.SamtaleTypeCodeList;

namespace Star.CrossDomainTest.Tests.DFDG.EksternKommunikation;

public class WebserviceBeskederTest : TestBase
{
    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_UnemploymentFundSubscription_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

        const Star.EksternKommunikation.CodeLists.EntityTypeCodeList entityType = Star.EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription((int)entityType, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, baseUrl);
        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription((int)entityType, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, "/webhook");
        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).CallWithWait(x => x.Cv.V3.CreateCv());
        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).CallWithWait(x => x.Cv.V3.CreateDriversLicense());

        await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
        {
            x.Requests.Count.Should().Be(1);
            x.Requests.Single().WasMatched.Should().BeTrue();
            x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
        });
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_JobcenterSubscriptionSetupWithServices_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager(jobCenter: jobcenterId, municipality: "530");

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        // Arrange
        string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
        var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName, "starsub");
        var handle = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

        List<SyncAbonnementDto> subscriptions = new List<SyncAbonnementDto>
                {
                    new (entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
                };
        var createRequest4 = new SyncAbonnementRequestDto(subscriptions, handle.ReturnValue);
        await executor.InEksternKommunikation().AsStar().CallWithWait(x => x.Abonnement.V1.SyncAbonnementer(createRequest4));

        // Act
        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).CallWithWait(x => x.Cv.V3.CreateCv());
        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).CallWithWait(x => x.Cv.V3.CreateDriversLicense());

        // Assert
        await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
        {
            x.Requests.Count.Should().Be(1);
            x.Requests.Single().WasMatched.Should().BeTrue();
            x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
        });
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    [Ignore("Does not return expected SystemId")]
    public async Task ReceivedEvent_WithKnownCertificate_ExpectWsmMetadataToContainSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();
        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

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

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    public async Task ReceivedEvent_WithUnknownCertificate_ExpectWsmMetadataToContainDefaultSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder
             .Create()
             .WithMunicipality("101")
             .WithJobCenter("10100")
             .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
             .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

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

    [Test, Owner(Team.Kontaktforloeb)]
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

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager(jobCenter: jobcenterId, municipality: "530");

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl0 = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            string baseUrl1 = executor.Environment.Webhooks[1].ToDockerHttpEndpoint();

            var createRequestSystem0 = new CreateAbonnerendeSystemRequestDto(baseUrl0, clientSystem, systemName0, "starsub");
            Guid systemIdentifier0 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem0))).ReturnValue;

            var createRequestSystem1 = new CreateAbonnerendeSystemRequestDto(baseUrl1, clientSystem, systemName1, "starsub2");
            Guid systemIdentifier1 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem1))).ReturnValue;

            List<SyncAbonnementDto> subscriptions0 = new List<SyncAbonnementDto>
                {
                    new SyncAbonnementDto(entityType0, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
                };
            var createRequestAbonnement0 = new SyncAbonnementRequestDto(subscriptions0, systemIdentifier0);
            await executor.InEksternKommunikation().AsStar().CallWithWait(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement0));

            List<SyncAbonnementDto> subscriptions1 = new List<SyncAbonnementDto>
                {
                    new SyncAbonnementDto(entityType1, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
                };
            var createRequestAbonnement1 = new SyncAbonnementRequestDto(subscriptions1, systemIdentifier1);
            await executor.InEksternKommunikation().AsStar().CallWithWait(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement1));

            var createUnderretningRequestDto = new CreateUnderretningRequestDto(null, DateTime.Today, null, "Underretning i Tværgående test", null, Star.VisiteringOgStatus.ClientApi.Shared.NUPHTypeCodeList.AfslagEllerOphoerPaaHenvistJob);
            var handle = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateUnderretning(createUnderretningRequestDto));

            // Act
            var createForespoergselPaaYderligereOplysningRequestDto = new CreateForespoergselPaaYderligereOplysningRequestDto("Jeg har et spørgsmål", handle.ReturnValue.UnderretningIdentifier, null);
            await executor.InVisiteringOgStatus().AsJobCenter().CallWithWait(x => x.Underretning.V1.CreateForespoergselPaaYderligereOplysning(createForespoergselPaaYderligereOplysningRequestDto));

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
            await executor.InVisiteringOgStatus().AsUnemploymentFund().CallWithWait(x => x.Underretning.V1.CreateSvarPaaYderligereOplysning(createSvarPaaYderligereOplysningRequestDto));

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

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    // [TestCaseNumber(70811)]
    public async Task ReceivedWebServiceMessage_JobcenterSubscription_Expect_Indkaldelse()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithKontaktforloeb()
            .WithMockServerWebHook("Success"); //webhook index [0]

        const string jobcenterId = "53000";
        const string systemName = "System 0";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager(jobCenter: jobcenterId, municipality: "530");

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        // Arrange
        string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
        var createRequestSystem = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName, "starsub");
        Guid systemIdentifier = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem))).ReturnValue;

        await CreateSubscription(jobcenterId, EntityTypeCodeList.Indkaldelse, executor, systemIdentifier);

        // Act
        Guid indkaldelseId = await CreateIndkaldelse(executor);

        // Assert
        await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
        {
            x.Requests.Count.Should().Be(1, "CreateIndkaldelse should trigger a publish of a web service message");
            x.Requests.Single().WasMatched.Should().BeTrue();
            x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

            JObject bodyJson = JObject.Parse(x.Requests.Single().Request.Body);
            Assert.That((int)IndkaldelseshaendelseTypeCodeList.IndkaldelsesoprettelseellerOpdatering, Is.EqualTo((int)bodyJson["Body"]["Indkaldelsehaendelsestype"]));

            AssertMetadataInIndkaldelseWsbSentToJobcenter(executor, bodyJson, jobcenterId, indkaldelseId, ChangeTypeCodeList.Create);
        });

        // Arrange
        await executor.InCustomMockServer(executor.Environment.Webhooks[0]).ClearRequestLog();

        // Act
        await executor.InKontaktforloeb().AsJobCenter().CallWithWait(x => x.Indkaldelse.V1.DeleteIndkaldelse(indkaldelseId, Star.Kontaktforloeb.ClientApi.Shared.AflysningsaarsagTypeCodeList.MyndighedAflyserSamtalen, "Møde ønskes ikke"));

        // Assert
        await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
        {
            x.Requests.Count.Should().Be(1, "DeleteIndkaldelse should trigger a publish of a web service message");
            x.Requests.Single().WasMatched.Should().BeTrue();
            x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

            JObject bodyJson = JObject.Parse(x.Requests.Single().Request.Body);
            Assert.That((int)IndkaldelseshaendelseTypeCodeList.Aflyst, Is.EqualTo((int)bodyJson["Body"]["Indkaldelsehaendelsestype"]));

            AssertMetadataInIndkaldelseWsbSentToJobcenter(executor, bodyJson, jobcenterId, indkaldelseId, ChangeTypeCodeList.Delete);
        });
    }

    private static void AssertMetadataInIndkaldelseWsbSentToJobcenter(TestExecutor executor, JObject bodyJson, string jobcenterId, Guid indkaldelseId, ChangeTypeCodeList changetype)
    {
        JObject metadataJson = (JObject)bodyJson["Metadata"];
        Assert.That((int)OrganisationTypeCodeList.JobCenter, Is.EqualTo((int)metadataJson["Oprindelse"]["RegistrerendeMyndighed"]["OrganisationType"]));
        Assert.That(jobcenterId, Is.EqualTo(metadataJson["Oprindelse"]["RegistrerendeMyndighed"]["OrganisationKode"].ToString()));
        Assert.That((int)ClientSystemTypeCodeList.Andet, Is.EqualTo((int)metadataJson["Oprindelse"]["SystemId"]));
        Assert.That(ClientSystemTypeCodeList.Andet.ToString(), Is.EqualTo(metadataJson["Oprindelse"]["Systemnavn"].ToString()));
        Assert.That((int)EntityTypeCodeList.Indkaldelse, Is.EqualTo((int)metadataJson["EntitetstypeId"]));
        Assert.That(EntityTypeCodeList.Indkaldelse.ToString(), Is.EqualTo(metadataJson["EntitetstypeNavn"].ToString()));
        Assert.That(indkaldelseId, Is.EqualTo(new Guid(metadataJson["EksternIdentifier"].ToString())));
        Assert.That(executor.TestPerson.CivilRegistrationIdentifier, Is.EqualTo(metadataJson["Identifikation"].ToString()));
        Assert.That((int)IdentificationTypeCodeList.CPR, Is.EqualTo((int)metadataJson["IdentifikationstypeId"]));
        Assert.That(IdentificationTypeCodeList.CPR.ToString(), Is.EqualTo(metadataJson["IdentifikationstypeNavn"].ToString()));
        Assert.That((int)changetype, Is.EqualTo((int)metadataJson["AendringstypeId"]));
        Assert.That(changetype.ToString(), Is.EqualTo(metadataJson["AendringstypeNavn"].ToString()));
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

    private static async Task CreateSubscription(string jobcenterId, EntityTypeCodeList entityType, TestExecutor executor, Guid systemIdentifier)
    {
        List<SyncAbonnementDto> subscriptions = new List<SyncAbonnementDto>
            {
                new SyncAbonnementDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
        var createRequestAbonnement = new SyncAbonnementRequestDto(subscriptions, systemIdentifier);
        await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement));
    }

    private static async Task TriggerWebhookInvocation(TestExecutor executor, string baseUrl, string webhook)
    {
        const Star.EksternKommunikation.CodeLists.EntityTypeCodeList externalMessageTypeId = Star.EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";

        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription((int)externalMessageTypeId, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, baseUrl);
        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription((int)externalMessageTypeId, Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AKasse, unemploymentFundId, systemName, webhook);

        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.CreateCv());
        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.CreateDriversLicense());
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithJobSearch()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithJobSearch()
            .WithEksternKommunikation()
            .WithMockServerWebHook("Success");
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithKontaktforloeb()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithKontaktforloeb()
            .WithEksternKommunikation();
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithVisiteringOgStatus()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithVisiteringOgStatus()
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
#pragma warning restore CS8602