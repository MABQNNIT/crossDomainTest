using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.FrameworkInternal
{
    [TestFixture]
    public class PersonaTest : ReusableEnvironmentTestBase
    {
        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetDagpengeModtager_ExpectNoError()
        {
            return BuildPerson((x, y) => TestPersonBuilder.DataCatalog.GetDagpengeModtager(null));
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtager);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsmodtagerIkkeVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsmodtagerIkkeVisiteret);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetKontanthjaelpsModtagerAktivitetsparat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetKontanthjaelpsModtagerAktivitetsparat);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraLedighed);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetDagpengemodtagerMedForsoeg_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetDagpengemodtagerMedForsoeg);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSygedagpengemodtagerFraBeskaeftigelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSygedagpengemodtagerFraBeskaeftigelse);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetSelvforsoergende_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetSelvforsoergende);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetIndvandrereOmfattetAfIntroduktionsforloebet_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetIndvandrereOmfattetAfIntroduktionsforloebet);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetBeskaeftigede_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetBeskaeftigede);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetHjemrejseydelsesmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetHjemrejseydelsesmodtager);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetFleksJobAnsat_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobAnsat);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetFleksJobVisiteret_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetFleksJobVisiteret);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetUddannelseshjaelpModtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUddannelseshjaelpModtager);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetJobParatKontakthjaelpsmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetJobParatKontakthjaelpsmodtager);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetUdenYdelse_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetUdenYdelse);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetRevalidering);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetForRevalidering_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetForRevalidering);
        }

        [Test, Owner(Team.Faellesteknisk)]
        [JiraIssue("TODO")]
        [Sequential]
        public Task PersonaTest_GetOvergangsydelsesmodtager_ExpectNoError()
        {
            return BuildPerson(TestPersonBuilder.DataCatalog.GetOvergangsydelsesmodtager);
        }

        private async Task BuildPerson(Func<string, string, ICrossDomainTestPersonBuilder> getPersonBuilder)
        {
            string jobCenter = "10100";
            string municipality = "101";
            ICrossDomainTestPersonBuilder builder = getPersonBuilder(jobCenter, municipality);

            await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
            {
            }
        }

        protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithJobSearch()
                .WithVisiteringOgStatus()
                .WithKontaktforloeb()
                .WithEksternKommunikation()
                .WithBorgerkommunikation()
                .WithEksterneData()
                .WithVirksomhedsindsats()
                .WithYdelsesudstilling();
            //.WithMatch();
        }
    }
}