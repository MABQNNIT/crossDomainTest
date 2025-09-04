using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.Borgerindsats
{
    public class BorgerindsatsSmokeTest : ReusableEnvironmentTestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO"), Ignore("To improve pipeline performance")]
        public async Task BorgerindsatsSimpleTest()
        {
            ITestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats();
        }
    }
}
