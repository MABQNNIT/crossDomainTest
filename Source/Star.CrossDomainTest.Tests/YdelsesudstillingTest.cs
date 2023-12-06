using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class YdelsesudstilligTest
    {
        [Test]
        public async Task YdelsesudstillingSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InYdelsesudstilling().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithYdelsesudstillingDb()
                .WithYdelsesudstillingWebApi()
                .WithYdelsesudstillingEventReceiver(StarApplication.Borgerkommunikation, StarApplication.EksterneData, StarApplication.Taxonomy, StarApplication.VisiteringOgStatus);
        }
    }
}
