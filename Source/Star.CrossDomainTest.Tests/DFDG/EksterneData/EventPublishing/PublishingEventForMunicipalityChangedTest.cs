using Star.Borgerkommunikation.ClientApi.V1.Jobcentertilknytning;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForMunicipalityChangedTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TODO")]
        [TestCase(false)]
        [TestCase(true)]
        // [TestCaseNumber(69645)]
        public async Task PublishBorgerstamdataOpdateretEvent_WithMunicipalityChange_ExpectSeveralEffects(bool newJobcenterHasPulledCitizen)
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();

            Guid indkaldelseIdentifier = Guid.NewGuid();
            DateTime moedeStart = DateTime.Now.AddDays(10);

            DateTime andenAktoerInitialStartDato = DateTime.Today.AddDays(-100);
            DateTime andenAktoerInitialSlutDato = DateTime.Today.AddDays(100);

            int newMunicipality = 530;
            int newJobcenter = newMunicipality * 100 + 1;

            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.Create()
                .WithJobCenter("10101")
                .WithMunicipality("101")
                .InBorgerkommunikation(x => x.WithMasterData())
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .InBorgerkommunikation(x => x.WithCompanyCoreDataAndProductionUnit("12345678", "1234567890"))
                .WithExternalOperatorRun("12345678", "10101", andenAktoerInitialStartDato, andenAktoerInitialSlutDato)
                .InKontaktforloeb(x => x?.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart, moedeStart.AddMinutes(30))));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                // Check at alt er sat korrekt op
                var jobcentertilknytningBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.That(10101, Is.EqualTo(jobcentertilknytningBefore.ReturnValue.Jobcentertilknytning.JobcenterKode));

                var henvisningerBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.That(1, Is.EqualTo(henvisningerBefore.ReturnValue.Henvisninger.Count));
                Assert.That(andenAktoerInitialSlutDato, Is.EqualTo(henvisningerBefore.ReturnValue.Henvisninger.ElementAt(0).SlutDato));

                var indkaldelserBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.That(1, Is.EqualTo(indkaldelserBefore.ReturnValue.Indkaldelser.Count));

                // Act
                if (newJobcenterHasPulledCitizen)
                {
                    UpdateJobcentertilknytningRequestDto request = new(newJobcenter);
                    await executor.InBorgerkommunikation().AsJobCenter("53000").Call(x => x.Jobcentertilknytning.V1.UpdateJobcentertilknytning(request));

                    // Assert
                    var jobcentertilknytningForPulledCitizen = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                    Assert.That(newJobcenter, Is.EqualTo(jobcentertilknytningForPulledCitizen.ReturnValue.Jobcentertilknytning.JobcenterKode));

                    var henvisningerForPulledCitizen = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                    Assert.That(1, Is.EqualTo(henvisningerForPulledCitizen.ReturnValue.Henvisninger.Count));
                    Assert.That(andenAktoerInitialSlutDato, Is.EqualTo(henvisningerForPulledCitizen.ReturnValue.Henvisninger.ElementAt(0).SlutDato));

                    var indkaldelserForPulledCitizen = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                    Assert.That(1, Is.EqualTo(indkaldelserForPulledCitizen.ReturnValue.Indkaldelser.Count));
                }

                // Act
                // Opdatér kommune i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, testPerson) => InsertMunicipalityChange(newMunicipality, db, testPerson));
                await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at alle events er håndteret også de videresendte events fra Borgerkommunikation
                // Assert
                var jobcentertilknytningAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.That(newJobcenter, Is.EqualTo(jobcentertilknytningAfter.ReturnValue.Jobcentertilknytning.JobcenterKode));

                var henvisningerAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.That(1, Is.EqualTo(henvisningerAfter.ReturnValue.Henvisninger.Count));
                Assert.That(DateTime.Today, Is.EqualTo(henvisningerAfter.ReturnValue.Henvisninger.ElementAt(0).SlutDato));

                var indkaldelserAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.That(0, Is.EqualTo(indkaldelserAfter.ReturnValue.Indkaldelser.Count));
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                .WithKontaktforloeb()
                .WithBorgerkommunikation()
                .WithEksterneData();
        }
    }
}