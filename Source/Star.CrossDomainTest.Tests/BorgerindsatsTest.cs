using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest
    {
        [Test]
        public async Task BorgerindsatsSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithBorgerindsatsDb()
                .WithBorgerindsatsWebApi()
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus);
        }
    }
}
