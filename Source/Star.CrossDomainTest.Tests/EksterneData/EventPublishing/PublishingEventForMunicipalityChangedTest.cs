using Star.CrossDomainTest.Infrastructure;
using Star.Foundation.Framework.CodeListEnums;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForMunicipalityChangedTest
    {
        [Test]
        public async Task PublishBorgerstamdataOpdateretEvent_WithMunicipalityChange_ExpectSeveralEffects()
        {
            IContainerEnvironmentBuilder environment = CreateEnvironment();

            Guid indkaldelseIdentifier = Guid.NewGuid();
            DateTime moedeStart = DateTime.Now.AddDays(10);

            int newMunicipality = 157;

            TestPersonBuilder builder = TestPersonBuilder.Create(environment)
                .InBorgerkommunikation(x => x.WithAuthorityDirectMunicipalityJobCenterRelationTestData(newMunicipality))
                .WithJobCenter("10101")
                .WithMunicipality("101")
                .WithContactGroup(ContactGroupCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .InBorgerkommunikation(x => x.WithCompanyCoreDataAndProductionUnit("12345678", "1234567890"))
                .WithExternalOperatorRun("12345678", "10101", DateTime.Today.AddDays(-100), null)
                .InKontaktforloeb(x => x.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart)));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
            {
                var Jobcentertilknytning = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(10101, Jobcentertilknytning.ReturnValue.Jobcentertilknytning.JobcenterKode);

                var henvisninger = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetHenvisningerForJobcenter(10101));
                Assert.AreEqual(1, henvisninger.ReturnValue.AndenAktoererDto.Count());

                var indkaldelser = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(1, indkaldelser.ReturnValue.Indkaldelser.Count());

                // Opdatér kommune i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationAsync((db, testPerson) => InsertMunicipalityChange(newMunicipality, db, testPerson));
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at alle events er håndteret også de videresendte event fra Borgerkommunikation
                await handle.WaitForAllEventsToComplete();

                Jobcentertilknytning = await executor.InBorgerkommunikation().AsStar().Call(x => x.Jobcentertilknytning.V1.GetJobcentertilknytning());
                Assert.AreEqual(newMunicipality * 100 + 1, Jobcentertilknytning.ReturnValue.Jobcentertilknytning.JobcenterKode);

                henvisninger = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetHenvisningerForJobcenter(10101));
                Assert.AreEqual(0, henvisninger.ReturnValue.AndenAktoererDto.Count());

                indkaldelser = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(0, indkaldelser.ReturnValue.Indkaldelser.Count());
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