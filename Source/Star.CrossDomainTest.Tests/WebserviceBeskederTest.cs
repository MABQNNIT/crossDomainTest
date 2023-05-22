using FluentAssertions;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Linq;
using System.Threading.Tasks;
using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.Tests;

internal class WebserviceBeskederTest
{
    [Test]
    //[IntTest]
    //[TestCaseNumber(48057)]
    public async Task ReceivedEvent_UnemploymentFundSubscription_ExpectMessages()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        const string unemploymentFundId = "15";

        TestPersonBuilder builder = TestPersonBuilder
            .Create(environment)
            .WithMunicipality("101")
            .WithJobCenter("10100")
            .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
            .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            string systemName = "System 1";
            string baseUrl = environment.Webhook!.ToDockerHttpEndpoint();
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupPermittedSubscription(1, 2, unemploymentFundId, systemName, baseUrl);
            await executor.InEksternKommunikation().GetSubscriptionBuilder().SetupSubscription(1, 2, unemploymentFundId, systemName, "/WebHook");

            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCv());
            await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateDriversLicense());

            await executor.InCustomMockServer(environment.Webhook!).Verify(x =>
            {
                x.Requests.Count.Should().Be(1);
                x.Requests.Single().WasMatched.Should().BeTrue();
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