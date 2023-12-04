using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class VisiteringOgStatusTest
    {
        [Test]
        public async Task VisiteringOgStatusSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithVisiteringOgStatusDb()
                .WithVisiteringOgStatusWebApi()
                .WithVisiteringOgStatusEventReceiver(StarApplication.Borgerkommunikation, StarApplication.DFDG/*, StarApplication.EksterneData //Denne eventreceiver er disabled i services.xml og forventes at tages i brug i fremtiden. (DS-13378)*/)
                ;
        }
    }
}
