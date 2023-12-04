using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class PlanTest
    {
        [Test]
        public async Task Citizen_WithPlanAndResettingInterview_ExpectNewMinPlan()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                var minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
                Assert.AreEqual(1, minplanversioner.ReturnValue.MinPlanVersioner.Count());
                await executor.InKontaktforloeb().AsStar().Call(x => x.AfholdtSamtale.V1.CreateAfholdtSamtale());
                minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
                Assert.AreEqual(2, minplanversioner.ReturnValue.MinPlanVersioner.Count());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithBorgerindsatsDb()
                .WithBorgerindsatsWebApi()
                .WithKontaktforloebDb()
                .WithKontaktforloebWebApi()
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus, StarApplication.Kontaktforloeb);
        }
    }
}
