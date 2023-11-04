using FluentAssertions;
using Star.CrossDomainTest.Infrastructure;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.VisiteringOgStatus.ClientApi.V1.Underretning;

namespace Star.CrossDomainTest.Tests;

internal class WebserviceBeskederTest
{
    [Test]
    public async Task ReceivedEvent_UnemploymentFundSubscription_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environmentBuilder);

        const EksternKommunikation.CodeLists.EntityTypeCodeList entityType = EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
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
    public async Task ReceivedEvent_JobcenterSubscriptionSetupWithServices_ExpectMessages()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager(environmentBuilder, jobcenterId, "530");
        
        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            var handle = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtAbonnementRequestDto(entityType, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequest2));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, handle.ReturnValue);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            List<CreateAbonnementDto> subscriptions = new List<CreateAbonnementDto>
            {
                new (entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequest4 = new CreateAbonnementRequestDto(subscriptions, handle.ReturnValue);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequest4));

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
    public async Task ReceivedEvent_WithKnownCertificate_ExpectWsmMetadataToContainSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();
        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environmentBuilder);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Assign the certifcate used in CrossDomainTests as belonging to the client system 'EdoraJobTech'
            var clientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.EdoraJobTech;
            await executor.InEksternKommunikation().StoreClientSystemCertificate(Constants.ModerniseringFunktionscertifikatCertInfo.SubjectName, clientSystemType);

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
    public async Task ReceivedEvent_WithUnknownCertificate_ExpectWsmMetadataToContainDefaultSystemInfo()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environmentBuilder)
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

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environmentBuilder, jobcenterId, "530");

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            // Arrange
            string baseUrl0 = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
            string baseUrl1 = executor.Environment.Webhooks[1].ToDockerHttpEndpoint();

            var createRequestSystem0 = new CreateAbonnerendeSystemRequestDto(baseUrl0, clientSystem, systemName0);
            Guid systemIdentifier0 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem0))).ReturnValue;

            var createRequestSystem1 = new CreateAbonnerendeSystemRequestDto(baseUrl1, clientSystem, systemName1);
            Guid systemIdentifier1 = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem1))).ReturnValue;

            var createRequestTilladtAbonnement0 = new CreateTilladtAbonnementRequestDto(entityType0, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequestTilladtAbonnement0));

            var createRequestTilladtAbonnement1 = new CreateTilladtAbonnementRequestDto(entityType1, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequestTilladtAbonnement1));

            var createRequestTilladtSystemAbonnement0 = new CreateTilladtSystemAbonnementRequestDto(entityType0, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier0);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement0));

            var createRequestTilladtSystemAbonnement1 = new CreateTilladtSystemAbonnementRequestDto(entityType1, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier1);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement1));

            List<CreateAbonnementDto> subscriptions0 = new List<CreateAbonnementDto>
            {
                new CreateAbonnementDto(entityType0, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequestAbonnement0 = new CreateAbonnementRequestDto(subscriptions0, systemIdentifier0);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequestAbonnement0));

            List<CreateAbonnementDto> subscriptions1 = new List<CreateAbonnementDto>
            {
                new CreateAbonnementDto(entityType1, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequestAbonnement1 = new CreateAbonnementRequestDto(subscriptions1, systemIdentifier1);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequestAbonnement1));

            var createUnderretningRequestDto = new CreateUnderretningRequestDto(null, DateTime.Today, null, "Underretning i Tværgående test", null, VisiteringOgStatus.ClientApi.Shared.NUPHTypeCodeList.AfslagEllerOphoerPaaHenvistJob);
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

    private static async Task TriggerWebhookInvocation(TestExecutor executor, string baseUrl, string webhook)
    {
        const EksternKommunikation.CodeLists.EntityTypeCodeList externalMessageTypeId = EksternKommunikation.CodeLists.EntityTypeCodeList.Cv;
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
            .WithProfileData()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithEksternkommunikationDb()
            .WithEksternkommunikationFromFoundationEventReceiver()
            .WithEksternkommunikationWebApi()
            .WithEksternkommunikationQueuedMessageDispatchService()
            .WithMockServerWebHook("Success");
    }

    private static IContainerEnvironmentBuilder GetEnvironmentWithVisiteringOgStatus()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithProfileData()
            .WithRabbitMq()
            .WithVisiteringOgStatusDb()
            .WithVisiteringOgStatusWebApi()
            .WithEksternkommunikationDb()
            .WithEksternkommunikationFromFoundationEventReceiver()
            .WithEksternkommunikationWebApi()
            .WithEksternkommunikationQueuedMessageDispatchService();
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