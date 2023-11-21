namespace Star.CrossDomainTest.Tests
{
    public class PersonaTest
    {
        private static int _organisationCounter = 100;
        private static IContainerEnvironment? _environment = null;

        [Test]
        [Sequential]
        public async Task PersonaTest_GetDagpengeModtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengeModtager);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetKontanthjaelpsmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetKontanthjaelpsmodtagerIkkeVisiteret_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtagerIkkeVisiteret);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetKontanthjaelpsModtagerAktivitetsparat_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsModtagerAktivitetsparat);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetSygedagpengemodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraLedighed);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetDagpengemodtagerMedForsoeg_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengemodtagerMedForsoeg);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetSygedagpengemodtagerFraBeskaeftigelse_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraBeskaeftigelse);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetSelvforsoergende_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSelvforsoergende);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetIndvandrereOmfattetAfIntroduktionsforloebet_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetIndvandrereOmfattetAfIntroduktionsforloebet);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetBeskaeftigede_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetBeskaeftigede);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetHjemrejseydelsesmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetHjemrejseydelsesmodtager);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetFleksJobAnsat_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobAnsat);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetFleksJobVisiteret_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobVisiteret);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetUddannelseshjaelpModtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetUddannelseshjaelpModtager);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetJobParatKontakthjaelpsmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetJobParatKontakthjaelpsmodtager);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetUdenYdelse_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetUdenYdelse);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetRevalidering_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetRevalidering);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetForRevalidering_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetForRevalidering);
        }

        [Test]
        [Sequential]
        public async Task PersonaTest_GetOvergangsydelsesmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetOvergangsydelsesmodtager);
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            if (_environment is IAsyncDisposable disposable)
            {
                await disposable.DisposeAsync();
            }
        }

        private async Task BuildPerson(Func<string, string, TestPersonBuilder> personBuilder)
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            string jobCenter = (_organisationCounter * 100).ToString();
            string municipality = _organisationCounter.ToString();
            _organisationCounter++;

            var builder = personBuilder(jobCenter, municipality);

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
                .WithProfileData()
                .WithStagingDwh()
                .WithJobSearchDb()
                .WithBorgerindsatsDb()
                .WithBorgerkommunikationDb()
                .WithEksternkommunikationDb()
                .WithEksterneDataDb()
                .WithMatchDb()
                .WithKontaktforloebDb()
                //.WithVirksomhedsIndsatsDb()
                .WithVisiteringOgStatusDb()
                .WithYdelsesudstillingDb();
        }
    }
}
