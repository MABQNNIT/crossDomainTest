using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests
{
    internal class WebserviceBeskederTest
    {
        [Test]
        public async Task ReceivedEvent_JobCenterSubscription_ExpectMessages()
        {
            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
                .WithJobSearchDb()
                .WithProfileData()
                .WithRabbitMq()
                .WithJobSearchWebApi()
                .WithEksternKommunikationDb()
                .WithEksternKommunikationEventReceiver()
                .WithEksternKommunikationWebApi()
                .WithMockServerWebHook("Success")
                .Build();
            
            int entityTypeId = 30000;
            string baseUrl = "https://test.url";
            string relativeUrl = "/test1";
            string systemName = "System 1";

            TestPersonBuilder builder = TestPersonBuilder
                .Empty()
                .WithMunicipality("101")
                .WithJobCenter("10100")
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                //await executor.InEksternKommunikation().AsStar().Call(x=> x.Abonnement.V1.)
                //await SetupKeydata(executor, ContactGroupTypeCodeList.Dagpengemodtager);

                //await executor.SubscriptionBuilder().SetupPermittedSubscription(1, 8, executor.TestPerson.JobCenterCode, systemName, baseUrl, executor.GetDbContext(), _securityContext);
                //await executor.SubscriptionBuilder().SetupSubscription(1, 8, executor.TestPerson.JobCenterCode, systemName, relativeUrl, executor.GetDbContext(), _securityContext);

                //SendExternalMessage evt = CreateExternalMessage(entityTypeId, executor.TestPerson.Cpr);

                //await executor.EventBrokerSimulator.SimulateEvent(evt);

                //EksternKommunikationContext context = executor.GetDbContext();
                //Assert.AreEqual(1, context.MessageForReceiver.Count());
                //Assert.AreEqual(1, context.MessageDistribution.Count());
                //var messageDistribution = await context.MessageDistribution.SingleAsync();
                //Assert.AreEqual(baseUrl + relativeUrl, messageDistribution.WebhookUrl);
            }
        }
    }
}
