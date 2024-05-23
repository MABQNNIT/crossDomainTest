using Star.Foundation.WebApiCore.TestSuite.Attributes;
using static Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats.RehabiliteringsforloebV1Facade;

namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest : ReusableEnvironmentTestBase
    {
        [Test]
        [JiraIssue("TODO")]
        public async Task BorgerindsatsSimpleTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        [Test]
        public async Task BorgerindsatsDefaultCreatePlanTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager().WithPersonCategory(PersonCategoryTypeCodeList.Jobklar);
            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultActivityTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultActivityTest()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                var updateGuid = await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.UpdateAktivitet(updateGuid.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationProcess()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultRehabilitationDocument()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb());
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, (Action<CreateRehabiliteringsdokumentRequestDtoWrapper>)null));
            }
        }

        [Test]
        public async Task BorgerindsatsUpdateDefaultRehabilitationDocument()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb());
                var rehabDocument = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsdokument(rehabProcess.ReturnValue, (Action<CreateRehabiliteringsdokumentRequestDtoWrapper>)null));
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.UpdateRehabiliteringsdokument(rehabProcess.ReturnValue,rehabDocument.ReturnValue));
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaulIntegrationContract()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.Integrationslov.V1.CreateIntegrationslovsdata());
            }
        }

        [Test]
        public async Task BorgerindsatsCreateDefaultJobSearchDefinition()
        {
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                var rehabProcess = await executor.InBorgerindsats().AsStar().Call(x => x.KravTilJobsoegning.V1.CreateKravTilJobsoegning());
            }
        }
        
        protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats();
        }
    }
}
