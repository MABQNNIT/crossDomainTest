using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class KontaktforloebTest
    {
        [Test]
        public async Task KontatkforloebSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment);

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithKontaktforloebDb()
                .WithKontaktforloebWebApi()
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation, StarApplication.VisiteringOgStatus/*, StarApplication.EksterneData //Denne eventreceiver er disabled i services.xml og forventes at tages i brug i fremtiden (DS-13378)*/)
                .Build();
        }
    }
}
