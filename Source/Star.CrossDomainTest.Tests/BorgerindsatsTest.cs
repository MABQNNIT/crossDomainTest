using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest
    {
        private static IContainerEnvironment? _environment = null;

        [OneTimeSetUp]
        public void Init()
        {
            _environment = TestExecutor.StartReusableEnvironment(GetEnvironmentBuilder).GetAwaiter().GetResult();
        }

        [Test]
        [JiraIssue("TODO")]
        public async Task BorgerindsatsSimpleTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        [Test]
        public async Task BorgerindsatsDefaultCreatePlanTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager().WithPersonCategory(PersonCategoryTypeCodeList.Jobklar);
            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultActivityTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultActivityTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                var updateGuid = await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.UpdateAktivitet(updateGuid.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationProcess()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationDocument()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, null));
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultRehabilitationDocument()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(null));
                var rehabDocument = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, null));
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.UpdateRehabiliteringsdokument(rehabProcess.ReturnValue,rehabDocument.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaulIntegrationContract()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Integrationslov.V1.CreateIntegrationslovsdata());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultJobSearchDefinition()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, _environment!))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.KravTilJobsoegning.V1.CreateKravTilJobsoegning());
            }
        }


        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            if (_environment is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync();
            }
        }
        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats();
        }
    }
}
