using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Tests
{
    public class EksterneDataTest
    {
        [Test]
        public async Task EksterneDataSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .InEksterneData(x => x.WithJobCenterInformation("Jobcenter København", 10100));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InEksterneData().AsStar().Call(x => x.Jobcenter.V1.GetJobcenterOplysninger(10100));
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithRabbitMq()
                .WithEksterneDataDb()
                .WithEksterneDataWebApi();
        }
    }
}
