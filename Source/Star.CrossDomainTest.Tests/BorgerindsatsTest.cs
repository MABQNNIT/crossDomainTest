namespace Star.CrossDomainTest.Tests
{
    public class BorgerindsatsTest
    {
        [Test]
        public async Task BorgerindsatsSimpleTest()
        {
            IContainerEnvironment environment = ContainerEnvironmentBuilderFactory
                .Create()
                .WithRabbitMq()
                .WithProfileData()
                .WithBorgerindsatsDb().WithBorgerindsatsWebApi()
                .Build();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InBorgerindsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironment GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithBorgerindsatsDb()
                .WithBorgerindsatsWebApi()
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus)
                .Build();
        }
    }
}
