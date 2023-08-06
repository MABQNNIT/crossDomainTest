using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Threading.Tasks;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Tests
{
    public class KontaktforloebTest
    {
        [Test]
        public async Task KontatkforloebSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder
                .Create(environment)
                .WithMunicipality("101")
                .WithJobCenter("10100")
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), null);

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
