using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.V1.Underretning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests;

internal class WebserviceBeskederTest
{
    [Test]
    //[IntTest]
    //[TestCaseNumber(48057)]
    public async Task ReceivedEvent_UnemploymentFundSubscription_ExpectMessages()
    {
        IContainerEnvironmentBuilder environment = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagPengeModtager(environment);

        const int entityType = (int)EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";
        string baseUrl = environment.Webhooks[0].ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(entityType, 2, unemploymentFundId, systemName, baseUrl);
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(entityType, 2, unemploymentFundId, systemName, "/webhook");

            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.JobSearch);

            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
                //x.Requests.Single().Request.Url..Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    public async Task ReceivedEvent_JobcenterSubscriptionSetupWithServices_ExpectMessages()
    {
        IContainerEnvironmentBuilder environment = GetEnvironmentWithJobSearch();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager(environment, jobcenterId, "530");
        string baseUrl = environment.Webhooks[0].ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // Arrange
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtAbonnementRequestDto((int)entityType, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequest2));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto((int)entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            List<CreateAbonnementDto> subscriptions = new List<CreateAbonnementDto>
            {
                new (entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequest4 = new CreateAbonnementRequestDto(subscriptions, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequest4));

            // Act
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.JobSearch);

            // Assert
            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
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
        IContainerEnvironmentBuilder environment = GetEnvironmentWithJobSearch();
        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagPengeModtager(environment);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // Assign the certifcate used in CrossDomainTests as belonging to the client system 'EdoraJobTech'
            var clientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.EdoraJobTech;
            await executor.InEksternKommunikation().StoreClientSystemCertificate(Constants.ModerniseringFunktionscertifikatCertInfo.SubjectName, clientSystemType);

            string baseUrl = environment.Webhooks[0].ToDockerHttpEndpoint();
            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                var wsm = JsonSerializer.Deserialize<WebServiceMessageModel>(x.Requests.Single().Request.Body)!;
                wsm.Metadata.Oprindelse.SystemId.Should().Be((int)clientSystemType);
                wsm.Metadata.Oprindelse.Systemnavn.Should().Be(clientSystemType.ToString());
            });
        }
    }

    [Test]
    public async Task ReceivedEvent_WithUnknownCertificate_ExpectWsmMetadataToContainDefaultSystemInfo()
    {
        IContainerEnvironmentBuilder environment = GetEnvironmentWithJobSearch();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        string baseUrl = environment.Webhooks[0].ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
            {
                var wsm = JsonSerializer.Deserialize<WebServiceMessageModel>(x.Requests.Single().Request.Body)!;
                var defaultClientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.Andet;
                wsm.Metadata.Oprindelse.SystemId.Should().Be((int)defaultClientSystemType);
                wsm.Metadata.Oprindelse.Systemnavn.Should().Be(defaultClientSystemType.ToString());
            });
        }
    }

    [Test]
    public async Task ReceivedWebServiceMessage_JobcenterSubscription_Expect_NuphUddybendeSpoergsmaal_And_NuphUddybendeSvar()
    {
        IContainerEnvironmentBuilder environment = GetEnvironmentWithVisiteringOgStatus().Build();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.NuphUddybendeSpoergsmaal;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagPengeModtager(environment, jobcenterId, "530");
        string baseUrl = environment.Webhooks[0]!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // Arrange
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtAbonnementRequestDto((int)entityType, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequest2));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto((int)entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            List<CreateAbonnementDto> subscriptions = new List<CreateAbonnementDto>
            {
                new CreateAbonnementDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequest4 = new CreateAbonnementRequestDto(subscriptions, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequest4));

            var createUnderretningRequestDto = new CreateUnderretningRequestDto(null, DateTime.Today, null, "Underretning i Tværgående test", null, VisiteringOgStatus.ClientApi.Shared.NUPHTypeCodeList.AfslagEllerOphoerPaaHenvistJob);
            var response = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateUnderretning(createUnderretningRequestDto));
            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.VisiteringOgStatus);

            // Act
            var createForespoergselPaaYderligereOplysningRequestDto = new CreateForespoergselPaaYderligereOplysningRequestDto("Jeg har et spørgsmål", response.UnderretningIdentifier, null);
            await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateForespoergselPaaYderligereOplysning(createForespoergselPaaYderligereOplysningRequestDto));
            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.VisiteringOgStatus);

            // Assert
            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    public async Task ReceivedWebServiceMessage_JobcenterSubscription_Expect_NuphUddybendeSpoergsmaal_And_NuphUddybendeSvar_version2()
    {
        IContainerEnvironmentBuilder environment = GetEnvironmentWithVisiteringOgStatus()
            .WithMockServerWebHook("Success") //webhook 1
            .WithMockServerWebHook("Success") //webhook 2
            .Build();

        const string jobcenterId = "53000";
        const EntityTypeCodeList entityType = EntityTypeCodeList.NuphUddybendeSpoergsmaal;
        const string systemName = "System 1";
        const ClientSystemTypeCodeList clientSystem = ClientSystemTypeCodeList.DFDG;

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagPengeModtager(environment, jobcenterId, "530");
        string baseUrl = environment.Webhooks[0].ToDockerHttpEndpoint();
        string baseUrl2 = environment.Webhooks[1].ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // Arrange
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
            Guid systemIdentifier = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtAbonnementRequestDto((int)entityType, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequest2));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto((int)entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            List<CreateAbonnementDto> subscriptions = new List<CreateAbonnementDto>
            {
                new CreateAbonnementDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook1")
            };
            var createRequest4 = new CreateAbonnementRequestDto(subscriptions, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnement(createRequest4));

            var createUnderretningRequestDto = new CreateUnderretningRequestDto(null, DateTime.Today, null, "Underretning i Tværgående test", null, VisiteringOgStatus.ClientApi.Shared.NUPHTypeCodeList.AfslagEllerOphoerPaaHenvistJob);
            var response = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateUnderretning(createUnderretningRequestDto));
            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.VisiteringOgStatus);

            // Act
            var createForespoergselPaaYderligereOplysningRequestDto = new CreateForespoergselPaaYderligereOplysningRequestDto("Jeg har et spørgsmål", response.UnderretningIdentifier, null);
            await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Underretning.V1.CreateForespoergselPaaYderligereOplysning(createForespoergselPaaYderligereOplysningRequestDto));
            await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.VisiteringOgStatus);

            // Assert
            await executor.InCustomMockServer(environment.Webhooks[0]).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    private static async Task TriggerWebhookInvocation(TestExecutor executor, string baseUrl, string webhook)
    {
        const int externalMessageTypeId = (int)EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";

        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(externalMessageTypeId, 2, unemploymentFundId, systemName, baseUrl);
        await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(externalMessageTypeId, 2, unemploymentFundId, systemName, webhook);

        await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
        await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

        await executor.InEksternKommunikation().WaitForConsumedFoundationEventFrom(StarApplication.JobSearch);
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
            .WithMockServerWebHook("Success")
            .Build();
    }

    private static IContainerEnvironmentBuilderStep GetEnvironmentWithVisiteringOgStatus()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithProfileData()
            .WithRabbitMq()
            .WithVisiteringOgStatusDb()
            .WithVisiteringOgStatusWebApi()
            .WithEksternkommunikationDb()
            .WithEksternkommunikationFromFoundationEventReceiver()
            .WithEksternkommunikationWebApi();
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