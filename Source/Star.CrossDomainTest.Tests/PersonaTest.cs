namespace Star.CrossDomainTest.Tests
{
    public class PersonaTest
    {
        [Test]
        public async Task PersonaTest_GetDagpengeModtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengeModtager());
        }

        [Test]
        public async Task PersonaTest_GetKontanthjaelpsmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager());
        }

        [Test]
        public async Task PersonaTest_GetKontanthjaelpsmodtagerIkkeVisiteret_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtagerIkkeVisiteret());
        }

        [Test]
        public async Task PersonaTest_GetKontanthjaelpsModtagerAktivitetsparat_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsModtagerAktivitetsparat());
        }

        [Test]
        public async Task PersonaTest_GetSygedagpengemodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtager());
        }

        [Test]
        public async Task PersonaTest_GetDagpengemodtagerMedForsoeg_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengemodtagerMedForsoeg());
        }

        [Test]
        public async Task PersonaTest_GetSygedagpengemodtagerFraBeskaeftigelse_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraBeskaeftigelse());
        }

        [Test]
        public async Task PersonaTest_GetSelvforsoergende_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetSelvforsoergende());
        }

        [Test]
        public async Task PersonaTest_GetIndvandrereOmfattetAfIntroduktionsforloebet_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetIndvandrereOmfattetAfIntroduktionsforloebet());
        }

        [Test]
        public async Task PersonaTest_GetBeskaeftigede_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetBeskaeftigede());
        }

        [Test]
        public async Task PersonaTest_GetHjemrejseydelsesmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetHjemrejseydelsesmodtager());
        }

        [Test]
        public async Task PersonaTest_GetFleksJobAnsat_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobAnsat());
        }

        [Test]
        public async Task PersonaTest_GetFleksJobVisiteret_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobVisiteret());
        }

        [Test]
        public async Task PersonaTest_GetUddannelseshjaelpModtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetUddannelseshjaelpModtager());
        }

        [Test]
        public async Task PersonaTest_GetJobParatKontakthjaelpsmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetJobParatKontakthjaelpsmodtager());
        }

        [Test]
        public async Task PersonaTest_GetUdenYdelse_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetUdenYdelse());
        }

        [Test]
        public async Task PersonaTest_GetRevalidering_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetRevalidering());
        }

        [Test]
        public async Task PersonaTest_X_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetForRevalidering());
        }

        [Test]
        public async Task PersonaTest_GetOvergangsydelsesmodtager_ExpectNoError()
        {
            await BuildPerson(TestPersonBuilder.DataCatalog.GetOvergangsydelsesmodtager());
        }

        private async Task BuildPerson(TestPersonBuilder personBuilder)
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            await using (TestExecutor executor = await TestExecutor.Create(personBuilder, environmentBuilder))
            {
            }
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                //.WithRabbitMq()
                .WithProfileData()
                .WithStagingDwh()
                .WithJobSearchDb()
                .WithBorgerindsatsDb()
                .WithBorgerkommunikationDb()
                .WithEksternkommunikationDb()
                .WithEksterneDataDb()
                .WithMatchDb()
                .WithKontaktforloebDb()
                .WithVirksomhedsIndsatsDb()
                .WithVisiteringOgStatusDb()
                .WithYdelsesudstillingDb();
        }
    }
}
