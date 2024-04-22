using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest
    {
        [Test]
        [JiraIssue("TODO")]
        public async Task BorgerindsatsSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        [Test]
        public async Task BorgerindsatsDefaultCreatePlanTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager().WithPersonCategory(PersonCategoryTypeCodeList.Jobklar);
            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultActivityTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultActivityTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var updateGuid = await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.UpdateAktivitet(updateGuid.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationProcess()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationDocument()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, null));
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultRehabilitationDocument()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
                var rehabDocument = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, null));
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.UpdateRehabiliteringsdokument(rehabProcess.ReturnValue,rehabDocument.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaulIntegrationContract()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Integrationslov.V1.CreateIntegrationslovsdata());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultJobSearchDefinition()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.KravTilJobsoegning.V1.CreateKravTilJobsoegning());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats();
        }
    }
}
