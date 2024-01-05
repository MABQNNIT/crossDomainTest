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
                .WithVisiteringOgStatus();
        }
    }
}
