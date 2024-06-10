using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using ContactGroupTypeCodeList = Star.VisiteringOgStatus.ClientApi.Shared.ContactGroupTypeCodeList;

namespace Star.CrossDomainTest.Tests.DFDG.Borgerindsats
{
    public class PlanTest
    {
        [Test]
        [JiraIssue("TODO")]
        //[TestCaseNumber(69801)]
        public async Task Citizen_WithPlanAndResettingInterview_ExpectNewMinPlan()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithKontaktforloeb();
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
        [JiraIssue("TODO")]
        //[TestCaseNumber(72921)]
        public async Task Citizen_WithPlanAndJobcenterChange_ExpectInactiveMinPlan()
        {
            string citizenJobcenter = "10100";
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithBorgerkommunikation();
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager().WithJobCenter(citizenJobcenter);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                var minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
                Assert.IsTrue(minplanversioner.ReturnValue.MinPlanVersioner.Last().Status.ErValid);
                await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.UpdateJobcentertilknytning());
                minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
                Assert.IsFalse(minplanversioner.ReturnValue.MinPlanVersioner.Last().Status.ErValid);
            }
        }

        [Test]
        [JiraIssue("TODO")]
        [Ignore("WIP")]
        //[TestCaseNumber(69802)]
        public async Task Citizen_WithKG7AndFlexjob_ExpectChangeToKG10()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithVisiteringOgStatus();
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetFleksJobVisiteret();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                var visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.AreEqual(ContactGroupTypeCodeList.Fleksjobvisiteret, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);

                //Kør batchjobbet: DFDG-TASS-HandleFromKG7ToKG10
                //IBatchJobResult handle = await executor.InBorgerindsats().RunBatchJob(x => x.DFDG-TASS-HandleFromKG7ToKG10);

                visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.AreEqual(ContactGroupTypeCodeList.Fleksjobansat, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats();
        }
    }
}
