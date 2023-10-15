using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest
    {
        [Test]
        public async Task BorgerindsatsSimpleTest()
        {
            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory
                .Create()
                .WithBorgerindsatsDb().WithBorgerindsatsWebApi()
                .Build(); 

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithBorgerindsatsDb()
                .WithBorgerindsatsWebApi()
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation, StarApplication.EksterneData, StarApplication.VisiteringOgStatus)
                .Build();
        }
    }
}
