namespace Star.CrossDomainTest.Tests
{
    public class MatchTest
    {
        [Test]
        public async Task MatchSimpleTest()
        {
            IContainerEnvironment environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InMatch().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironment GetEnvironment()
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
