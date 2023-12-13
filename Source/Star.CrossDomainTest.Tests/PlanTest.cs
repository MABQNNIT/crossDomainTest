using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class PlanTest
    {
        [Test]
        //[TestCaseNumber(69801)]
        public async Task Citizen_WithPlanAndResettingInterview_ExpectNewMinPlan()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithKontaktforloebDb().WithKontaktforloebWebApi();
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

        [Test]
        [Ignore("WIP")]
        //[TestCaseNumber(69802)]
        public async Task Citizen_WithKG7AndFlexjob_ExpectChangeToKG10()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithVisiteringOgStatusDb().WithVisiteringOgStatusWebApi();
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetFleksJobVisiteret();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                var visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.AreEqual(VisiteringOgStatus.ClientApi.Shared.ContactGroupTypeCodeList.Fleksjobvisiteret, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);

                //Kør batchjobbet: DFDG-TASS-HandleFromKG7ToKG10
                //IBatchJobResult handle = await executor.InBorgerindsats().RunBatchJob(x => x.DFDG-TASS-HandleFromKG7ToKG10);

                visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.AreEqual(VisiteringOgStatus.ClientApi.Shared.ContactGroupTypeCodeList.Fleksjobansat, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithBorgerindsatsDb()
                .WithBorgerindsatsWebApi()
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus, StarApplication.Kontaktforloeb);
        }
    }
}
