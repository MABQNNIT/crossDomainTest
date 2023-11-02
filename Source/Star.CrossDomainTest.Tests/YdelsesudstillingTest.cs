using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class YdelsesudstilligTest
    {
        [Test]
        public async Task YdelsesudstillingSimpleTest()
        {
            IContainerEnvironment environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InYdelsesudstilling().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironment GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithYdelsesudstillingDb()
                .WithYdelsesudstillingWebApi()
                .WithYdelsesudstillingEventReceiver(StarApplication.Borgerkommunikation, StarApplication.EksterneData, StarApplication.Taxonomy, StarApplication.VisiteringOgStatus)
                .Build();
        }
    }
}
