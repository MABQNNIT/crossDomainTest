using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.Ydelsesudstilling
{
    public class YdelsesudstillingSmokeTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        public async Task YdelsesudstillingSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InYdelsesudstilling().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                .WithYdelsesudstilling();
        }
    }
}
