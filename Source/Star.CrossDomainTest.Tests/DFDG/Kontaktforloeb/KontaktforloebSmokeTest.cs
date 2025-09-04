using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.DFDG.Kontaktforloeb
{
    public class KontaktforloebSmokeTest : TestBase
    {
        [Test, Owner(Team.Kontaktforloeb)]
        [JiraIssue("TODO"), Ignore("To improve pipeline performance")]
        public async Task KontatkforloebSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            ITestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithKontaktforloeb();
        }
    }
}
