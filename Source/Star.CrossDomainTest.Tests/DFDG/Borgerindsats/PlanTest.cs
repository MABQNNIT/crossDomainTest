using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using ContactGroupTypeCodeList = Star.VisiteringOgStatus.ClientApi.Shared.ContactGroupTypeCodeList;
using PlanVersionHaendelsesTypeCodeList = Star.Borgerindsats.ClientApi.Shared.PlanVersionHaendelsesTypeCodeList;

namespace Star.CrossDomainTest.Tests.DFDG.Borgerindsats
{
    public class PlanTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        //[TestCaseNumber(69801)]
        public async Task Citizen_WithPlanAndResettingInterview_ExpectNewMinPlan()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithKontaktforloeb();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);
            await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
            var minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversioner.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversioner.ReturnValue.MinPlanVersioner.First().PlanVersionHaendelsestyper.First(), Is.EqualTo(PlanVersionHaendelsesTypeCodeList.NyPlan));

            await executor.InKontaktforloeb().AsStar().Call(x => x.AfholdtSamtale.V1.CreateAfholdtSamtale());

            minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(2, Is.EqualTo(minplanversioner.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversioner.ReturnValue.MinPlanVersioner.First().PlanVersionHaendelsestyper.First(), Is.EqualTo(PlanVersionHaendelsesTypeCodeList.NyPlan));
            Assert.That(minplanversioner.ReturnValue.MinPlanVersioner.Last().PlanVersionHaendelsestyper.First(), Is.EqualTo(PlanVersionHaendelsesTypeCodeList.NyAftaleFraJobcenter));
        }

        [Test, Owner(Team.Plan)]
        [JiraIssue("PLAN-6566")]
        public async Task Citizen_WithPlanAndCloseContactGroup_ExpectErValidFlagSetToFalse()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithVisiteringOgStatus();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);
            await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());

            var minplanversioner1 = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversioner1.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversioner1.ReturnValue.MinPlanVersioner.Single().PlanVersionHaendelsestyper.Single(), Is.EqualTo(PlanVersionHaendelsesTypeCodeList.NyPlan));
            Assert.That(minplanversioner1.ReturnValue.MinPlanVersioner.Single().Status.ErValid, Is.True);

            //var contactGroups = await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.GetKontaktgrupper());
            //var contactGroupId = contactGroups.ReturnValue.Kontaktgrupper.First().KontaktgruppeId;
            //await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.UpdateKontaktgruppe(contactGroupId));

            // TODO: Nedenstående linje skal fjernes og ovenstående 3 udkommenterede linjer skal indsættes
            await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.CreateKontaktgruppe());

            var minplanversioner2 = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversioner2.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversioner2.ReturnValue.MinPlanVersioner.Single().Status.ErValid, Is.False);

            await executor.InVisiteringOgStatus().AsStar().Call(x => x.Enrollment.V1.CreateEnrollment());

            var minplanversioner3 = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversioner3.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversioner3.ReturnValue.MinPlanVersioner.Single().Status.ErValid, Is.False);
        }

        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        [Ignore("Testen fejler på, at der ikke findes stillingsbetegnelser i Taxonomy. Vi skal have fundet en løsning")]
        //[TestCaseNumber(73327)]
        public async Task GetPdfWithGetMinPlan()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithKomposit().WithBorgerkommunikation().WithKontaktforloeb().WithTaxonomy();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                var minplanversioner = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
                Assert.That(minplanversioner.ReturnValue.MinPlanVersioner.Count(), Is.EqualTo(1));

                Guid planId = minplanversioner.ReturnValue.MinPlanVersioner.Single().VersionId;
                var pdf = await executor.InKomposit().AsStar().Call(x => x.MinPlan.V1.GetMinPlan(planId, true));
                Assert.That(pdf.ReturnValue.MinPlanPdf.Base64Binary, Is.Not.Null, "Base64Binary is null");
                Assert.That(pdf.ReturnValue.MinPlanPdf.Base64Binary.Length > 10, Is.True, "Base64Binary is too short");
            }
        }

        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        [Ignore("WIP")]
        //[TestCaseNumber(69802)]
        public async Task Citizen_WithKG7AndFlexjob_ExpectChangeToKG10()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithVisiteringOgStatus();
            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetFleksJobVisiteret();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                var visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.That(ContactGroupTypeCodeList.Fleksjobvisiteret, Is.EqualTo(visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType));

                //Kør batchjobbet: DFDG-TASS-HandleFromKG7ToKG10
                //IBatchJobResult handle = await executor.InBorgerindsats().RunBatchJob(x => x.DFDG-TASS-HandleFromKG7ToKG10);

                visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                Assert.That(ContactGroupTypeCodeList.Fleksjobansat, Is.EqualTo(visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType));
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                //.WithMockServerDfdg("Simple1")
                .WithBorgerindsats();
        }
    }
}
