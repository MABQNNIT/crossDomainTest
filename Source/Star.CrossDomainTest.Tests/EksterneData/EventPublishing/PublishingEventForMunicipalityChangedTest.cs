using Star.Borgerkommunikation.ClientApi.V1.Jobcentertilknytning;
using Star.CrossDomainTest.Infrastructure;
using Star.Foundation.Framework.CodeListEnums;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForMunicipalityChangedTest
    {
        [Test]
        [TestCase(false)]
        [TestCase(true)]
        // [TestCaseNumber(69645)]
        public async Task PublishBorgerstamdataOpdateretEvent_WithMunicipalityChange_ExpectSeveralEffects(bool newJobcenterHasPulledCitizen)
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            Guid indkaldelseIdentifier = Guid.NewGuid();
            DateTime moedeStart = DateTime.Now.AddDays(10);

            DateTime andenAktoerInitialStartDato = DateTime.Today.AddDays(-100);
            DateTime andenAktoerInitialSlutDato = DateTime.Today.AddDays(100);

            int newMunicipality = 157;
            int newJobcenter = newMunicipality * 100 + 1;

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .InBorgerkommunikation(x => x.WithAuthorityDirectMunicipalityJobCenterRelationTestData(newMunicipality))
                .WithJobCenter("10101")
                .WithMunicipality("101")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .InBorgerkommunikation(x => x.WithCompanyCoreDataAndProductionUnit("12345678", "1234567890"))
                .WithExternalOperatorRun("12345678", "10101", andenAktoerInitialStartDato, andenAktoerInitialSlutDato)
                .InKontaktforloeb(x => x.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart, moedeStart.AddMinutes(30))));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                // TODO: Hvis følgende 3 kodelinjer kunne erstattes af noget i builderen, så ville det være pænere
                // Læg data i tabellen [Borgerkommunikation].[dbo].[Borgerstamdata] ved at sende et BorgerstamdataOpdateretEvent
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertMunicipalityChange(101, db, testPerson));
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at alle events er håndteret også de videresendte events fra Borgerkommunikation
                await handle.WaitForAllEventsToComplete();

                // Check at alt er sat korrekt op

                var JobcentertilknytningBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(10101, JobcentertilknytningBefore.ReturnValue.Jobcentertilknytning.JobcenterKode);

                var henvisningerBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.AreEqual(1, henvisningerBefore.ReturnValue.Henvisninger.Count());
                Assert.AreEqual(andenAktoerInitialSlutDato, henvisningerBefore.ReturnValue.Henvisninger.ElementAt(0).SlutDato);

                var indkaldelserBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(1, indkaldelserBefore.ReturnValue.Indkaldelser.Count());

                // Act
                
                if (newJobcenterHasPulledCitizen)
                {
                    UpdateJobcentertilknytningRequestDto request = new(newJobcenter);
                    // TODO: Jeg ville gerne kalde som Jobcenter i den følgende linje, men det virker ikke
                    //handleUpdate = await executor.InBorgerkommunikation().AsJobCenter(newJobcenter.ToString()).Call(x => x.Jobcentertilknytning.V1.UpdateJobcentertilknytning(request));
                    var handleUpdate = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.UpdateJobcentertilknytning(request));

                    await handleUpdate.WaitForAllEventsToComplete();

                    // Assert

                    var JobcentertilknytningForPulledCitizen = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                    Assert.AreEqual(newJobcenter, JobcentertilknytningForPulledCitizen.ReturnValue.Jobcentertilknytning.JobcenterKode);

                    var henvisningerForPulledCitizen = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                    Assert.AreEqual(1, henvisningerForPulledCitizen.ReturnValue.Henvisninger.Count());
                    Assert.AreEqual(andenAktoerInitialSlutDato, henvisningerForPulledCitizen.ReturnValue.Henvisninger.ElementAt(0).SlutDato);

                    var indkaldelserForPulledCitizen = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                    Assert.AreEqual(1, indkaldelserForPulledCitizen.ReturnValue.Indkaldelser.Count());
                }

                // Act

                // Opdatér kommune i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertMunicipalityChange(newMunicipality, db, testPerson));
                handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at alle events er håndteret også de videresendte events fra Borgerkommunikation
                await handle.WaitForAllEventsToComplete();

                // Assert

                var JobcentertilknytningAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(newJobcenter, JobcentertilknytningAfter.ReturnValue.Jobcentertilknytning.JobcenterKode);

                var henvisningerAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.AreEqual(1, henvisningerAfter.ReturnValue.Henvisninger.Count());
                Assert.AreEqual(DateTime.Today, henvisningerAfter.ReturnValue.Henvisninger.ElementAt(0).SlutDato);

                var indkaldelserAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(0, indkaldelserAfter.ReturnValue.Indkaldelser.Count());
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironment()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithBorgerkommunikationDb()
                .WithKontaktforloebDb()
                .WithBorgerkommunikationWebApi()
                .WithKontaktforloebWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation)
                .Build();
        }
    }
}