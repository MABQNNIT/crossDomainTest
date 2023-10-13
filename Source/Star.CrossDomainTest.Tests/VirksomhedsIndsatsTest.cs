using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class VirksomhedsIndsatsTest
    {
        [Test]
        public async Task VirksomhedsIndsatsSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InVirksomhedsIndsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithVirksomhedsIndsatsDb()
                .WithVirksomhedsIndsatsWebApi()
                .WithVirksomhedsIndsatsEventReceiver(StarApplication.EksterneData, StarApplication.VisiteringOgStatus, StarApplication.Taxonomy, StarApplication.Borgerkommunikation)
                .Build();
        }
    }
}
