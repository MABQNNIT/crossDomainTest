using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class VisiteringOgStatusTest
    {
        [Test]
        public async Task VisiteringOgStatusSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithVisiteringOgStatusDb()
                .WithVisiteringOgStatusWebApi()
                .WithVisiteringOgStatusEventReceiver(StarApplication.Borgerkommunikation, StarApplication.DFDG/*, StarApplication.EksterneData //Denne eventreceiver er disabled i services.xml og forventes at tages i brug i fremtiden. (DS-13378)*/)
                .Build();
        }
    }
}
