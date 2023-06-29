using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.EksternKommunikation.DomainModel.CodeLists.Static;
using Star.Foundation.Framework.Security;
using System;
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
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        const int externalMessageTypeId = (int)EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        const string unemploymentFundId = "15";
        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(externalMessageTypeId, 2, unemploymentFundId, systemName, baseUrl);
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(externalMessageTypeId, 2, unemploymentFundId, systemName, "/webhook");

            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InEksternKommunikation().WaitForConsumedEvent(StarApplication.JobSearch);

            await executor.InCustomMockServer(environment.Webhook).Verify(x =>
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
        IContainerEnvironmentBuilder environment = GetEnvironment();

        const string jobcenterId = "53000";

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("530")
            .WithJobCenter(jobcenterId)
            .WithContactGroup(ContactGroupCodeList.Kontanthjaelpsmodtager, DateTime.Now.AddDays(-10), null);

        const int externalMessageTypeId = (int)EntityTypeCodeList.Cv;
        const string systemName = "System 1";
        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, systemName);
            Guid systemIdentifier = await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtAbonnementRequestDto(externalMessageTypeId, OrganisationTypeCodeList.JobCenter);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtAbonnement(createRequest2));

            var createRequest3 = new CreateTilladtSystemAbonnementRequestDto(externalMessageTypeId, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest3));

            var createRequest4 = new CreateAbonnementRequestDto(externalMessageTypeId, null, DateTime.Now, "/webhook");
            await executor.InEksternKommunikation().AsJobCenter(jobcenterId).Call(x => x.Abonnement.V1.CreateAbonnement(createRequest4));

            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InEksternKommunikation().WaitForConsumedEvent(StarApplication.JobSearch);

            await executor.InCustomMockServer(environment.Webhook).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
                x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());
                //x.Requests.Single().Request.Url..Method.Should().Be(HttpMethod.Post.ToString());
            });
        }
    }

    [Test]
    public async Task ReceivedEvent_WithKnownCertificate_ExpectWsmMetadataToContainSystemInfo()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            // Assign the certifcate used in CrossDomainTests as belonging to the client system 'EdoraJobTech'
            var clientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.EdoraJobTech;
            await executor.InEksternKommunikation().StoreClientSystemCertificate(Constants.ModerniseringFunktionscertifikatFid, clientSystemType);

            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(environment.Webhook).Verify(x =>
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
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await TriggerWebhookInvocation(executor, baseUrl, "/webhook");

            await executor.InCustomMockServer(environment.Webhook).Verify(x =>
            {
                var wsm = JsonSerializer.Deserialize<WebServiceMessageModel>(x.Requests.Single().Request.Body)!;
                var defaultClientSystemType = Foundation.Framework.CodeListEnums.ClientSystemTypeCodeList.Andet;
                wsm.Metadata.Oprindelse.SystemId.Should().Be((int)defaultClientSystemType);
                wsm.Metadata.Oprindelse.Systemnavn.Should().Be(defaultClientSystemType.ToString());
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

        await executor.InEksternKommunikation().WaitForConsumedEvent(StarApplication.JobSearch);
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithProfileData()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithEksternKommunikationDb()
            .WithEksternKommunikationEventReceiver()
            .WithEksternKommunikationWebApi()
            .WithMockServerWebHook("Success")
            .Build();
    }

    // For now this is just a minimal representation of a WSM, only including
    // properties that are relevant for the tests. In the future, this might
    // code-generated from the published JSON-schema(s) of EksternKommunikation.
    private class WebServiceMessageModel
    {
        public WebServiceMessageHeaderModel Metadata { get; set; }
    }

    private class WebServiceMessageHeaderModel
    {
        public WebServiceMessageHeaderOriginModel Oprindelse { get; set; }
    }

    private class WebServiceMessageHeaderOriginModel
    {
        public int SystemId { get; set; }
        public string Systemnavn { get; set; }
    }
}