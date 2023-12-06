using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class VirksomhedsIndsatsTest
    {
        [Test]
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
                .WithProfileData()
                .WithRabbitMq()
                .WithVirksomhedsIndsatsDb()
                .WithVirksomhedsIndsatsWebApi()
                .WithVirksomhedsIndsatsEventReceiver(StarApplication.EksterneData, StarApplication.VisiteringOgStatus, StarApplication.Taxonomy, StarApplication.Borgerkommunikation);
        }
    }
}
