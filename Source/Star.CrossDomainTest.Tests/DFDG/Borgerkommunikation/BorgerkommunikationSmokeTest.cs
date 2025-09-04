using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.Borgerkommunikation
{
    public class BorgerkommunikationSmokeTest : TestBase
    {
        [Test, Owner(Team.Kontaktforloeb)]
        [JiraIssue("TODO")]
        public async Task BorgerkommunikationSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                .WithBorgerkommunikation();
        }
    }
}
