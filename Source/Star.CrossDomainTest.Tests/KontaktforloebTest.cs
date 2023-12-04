using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class KontaktforloebTest
    {
        [Test]
        public async Task KontatkforloebSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithKontaktforloebDb()
                .WithKontaktforloebWebApi()
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus/*, StarApplication.EksterneData //Denne eventreceiver er disabled i services.xml og forventes at tages i brug i fremtiden (DS-13378)*/)
                ;
        }
    }
}
