using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.EksternKommunikation.ClientApi.Shared;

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

        const string systemName = "System 1";
        const string unemploymentFundId = "15";
        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(1, 2, unemploymentFundId, systemName, baseUrl);
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(1, 2, unemploymentFundId, systemName, "/webhook");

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
    //[IntTest]
    //[TestCaseNumber(48057)]
    public async Task ReceivedEvent_UnemploymentFundSubscriptionSetupWithServices_ExpectMessages()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        const string systemName = "System 1";
        const string unemploymentFundId = "15";
        string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(1, 2, unemploymentFundId, systemName, baseUrl);
            //await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(1, 2, unemploymentFundId, systemName, "/webhook");

            var createRequest1 = new CreateAbonnerendeSystemRequestDto(baseUrl, systemName);
            Guid systemIdentifier = await executor.InEksternKommunikation().AsCitizen().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequest1));

            var createRequest2 = new CreateTilladtSystemAbonnementRequestDto(1, unemploymentFundId.ToString(), OrganisationTypeCodeList.AKasse, systemIdentifier);
            await executor.InEksternKommunikation().AsCitizen().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequest2));

            var createRequest3 = new CreateAbonnementRequestDto(1, null, DateTime.Now, "/webhook");
            await executor.InEksternKommunikation().AsCitizen().Call(x => x.Abonnement.V1.CreateAbonnement(createRequest3));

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
}