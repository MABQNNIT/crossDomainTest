using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests
{
    public class PersonaTest
    {
        private static IContainerEnvironment? _environment = null;

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetDagpengeModtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengeModtager);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtagerIkkeVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtagerIkkeVisiteret);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsModtagerAktivitetsparat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsModtagerAktivitetsparat);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraLedighed);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetDagpengemodtagerMedForsoeg_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengemodtagerMedForsoeg);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtagerFraBeskaeftigelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraBeskaeftigelse);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSelvforsoergende_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSelvforsoergende);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetIndvandrereOmfattetAfIntroduktionsforloebet_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetIndvandrereOmfattetAfIntroduktionsforloebet);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetBeskaeftigede_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetBeskaeftigede);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetHjemrejseydelsesmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetHjemrejseydelsesmodtager);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetFleksJobAnsat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobAnsat);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetFleksJobVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobVisiteret);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetUddannelseshjaelpModtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUddannelseshjaelpModtager);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetJobParatKontakthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetJobParatKontakthjaelpsmodtager);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetUdenYdelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUdenYdelse);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetRevalidering);
        }

        [Test]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetForRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetForRevalidering);
        }

        [Test]
        [JiraIssue("TODO")]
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
