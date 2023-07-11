using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Tests
{
    public class VirksomhedsIndsatsTest
    {
        [Test]
        public async Task VirksomhedsIndsatsSimpleTest()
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
                await executor.InVirksomhedsIndsats().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithVirksomhedsIndsatsDb()
                .WithVirksomhedsIndsatsWebApi()
                .WithVirksomhedsIndsatsBorgerkommEventreceiver()
                .WithVirksomhedsIndsatsEksterneDataEventreceiver()
                .WithVirksomhedsIndsatsVisiteringOgStatusEventreceiver()
                .WithVirksomhedsIndsatsTaxonomyEventreceiver()
                .Build();
        }
    }
}
