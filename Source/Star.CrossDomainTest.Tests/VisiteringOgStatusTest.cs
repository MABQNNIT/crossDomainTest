using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests
{
    public class VisiteringOgStatusTest
    {
        [Test]
        public async Task VisiteringOgStatusSimpleTest()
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
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            }
        }

        [Test]
        public async Task AttachTest()
        {
            IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerkommunikationDb()
                .WithStagingDwh()
                .WithProfileData()
                .WithEksternkommunikationDb()
                .WithJobSearchDb()
                .Build();

            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {   
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithVisiteringOgStatusDb()
                .WithVisiteringOgStatusWebApi()
                .WithVisiteringOgStatusBorgerkommEventreceiver()
                .WithVisiteringOgStatusDFDGEventreceiver()
                //.WithVisiteringOgStatusEksterneDataEventreceiver() //Denne eventreceiver er disabled i services.xml og forventes at tages i brug i fremtiden. (DS-13378)
                .Build();
        }
    }
}
