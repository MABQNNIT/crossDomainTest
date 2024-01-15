namespace Star.CrossDomainTest.Tests
{
    public class PersonaTest
    {
        private static IContainerEnvironment? _environment = null;

        [Test]
        [Sequential]
        public Task PersonaTest_GetDagpengeModtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengeModtager);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtagerIkkeVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtagerIkkeVisiteret);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsModtagerAktivitetsparat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsModtagerAktivitetsparat);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraLedighed);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetDagpengemodtagerMedForsoeg_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengemodtagerMedForsoeg);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtagerFraBeskaeftigelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraBeskaeftigelse);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetSelvforsoergende_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSelvforsoergende);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetIndvandrereOmfattetAfIntroduktionsforloebet_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetIndvandrereOmfattetAfIntroduktionsforloebet);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetBeskaeftigede_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetBeskaeftigede);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetHjemrejseydelsesmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetHjemrejseydelsesmodtager);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetFleksJobAnsat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobAnsat);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetFleksJobVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobVisiteret);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetUddannelseshjaelpModtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUddannelseshjaelpModtager);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetJobParatKontakthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetJobParatKontakthjaelpsmodtager);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetUdenYdelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUdenYdelse);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetRevalidering);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetForRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetForRevalidering);
        }

        [Test]
        [Sequential]
        public Task PersonaTest_GetOvergangsydelsesmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetOvergangsydelsesmodtager);
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            if (_environment is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync();
            }
        }

        private async Task BuildPerson(Func<string, string, TestPersonBuilder> getPersonBuilder)
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            string jobCenter = "10100";
            string municipality = "101";
            TestPersonBuilder builder = getPersonBuilder(jobCenter, municipality);

            await using (TestExecutor executor = await TestExecutor.Create(builder, GetEnvironment))
            {
            }
        }

        private async static Task<IContainerEnvironment> GetEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
        {
            return _environment ??= await GetEnvironmentBuilder().StartEnvironment(onAfterDatabaseStartup);
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithJobSearch()
                .WithVisiteringOgStatus()
                .WithKontaktforloeb()
                .WithEksternKommunikation()
                .WithBorgerkommunikation()
                .WithEksterneData()
                .WithVirksomhedsindsats()
                .WithYdelsesudstilling()
                .WithMatch();
        }
    }
}
