using Star.CrossDomainTest.Infrastructure;

namespace Star.CrossDomainTest.Tests
{
    public class EksterneDataTest
    {
        [Test]
        public async Task EksterneDataSimpleTest()
        {
            IContainerEnvironmentBuilder environment = GetEnvironment();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(environment).InEksterneData(x => x.WithJobCenterInformation("Jobcenter København", 10100));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                await executor.InEksterneData().AsStar().Call(x => x.Jobcenter.V1.GetJobcenterOplysninger(10100));
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithEksterneDataDb()
                .WithEksterneDataWebApi()
                .Build();
        }
    }
}
