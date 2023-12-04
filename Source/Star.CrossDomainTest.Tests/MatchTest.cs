using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class MatchTest
    {
        [Test]
        public async Task MatchSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InMatch().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithMatchDb()
                .WithMatchWebApi();
        }
    }
}
