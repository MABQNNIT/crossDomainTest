using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.Virksomhedsindsats
{
    [Owner(Team.Virksomhed)]
    public class VirksomhedsIndsatsSmokeTest : TestBase
    {
        [Test]
        [JiraIssue("TODO")]
        [Ignore("TODO: Fix senere")]
        public async Task VirksomhedsIndsatsSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InVirksomhedsIndsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithVirksomhedsindsats();
        }
    }
}
