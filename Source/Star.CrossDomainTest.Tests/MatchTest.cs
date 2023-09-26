namespace Star.CrossDomainTest.Tests
{
    public class MatchTest
    {
        [Test]
        public async Task MatchSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                //TODO: Fjern denne linje, når ssl bug er løst
                await Task.Delay(2000);

                await executor.InMatch().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithMatchDb()
                .WithMatchWebApi()
                .Build();
        }
    }
}
