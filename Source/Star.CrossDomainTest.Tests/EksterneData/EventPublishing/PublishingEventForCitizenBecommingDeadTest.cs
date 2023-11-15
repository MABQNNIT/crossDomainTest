using Star.Foundation.Framework.CodeListEnums;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForCitizenBecommingDeadTest
    {
        [Test]
        // [TestCaseNumber(11111)]
        public async Task PublishBorgerstamdataOpdateretEvent_WithCitizenBecommingDead_ExpectSeveralEffects()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();

            Guid indkaldelseIdentifier = Guid.NewGuid();
            DateTime moedeStart = DateTime.Now.AddDays(10);

            DateTime andenAktoerInitialStartDato = DateTime.Today.AddDays(-100);
            DateTime andenAktoerInitialSlutDato = DateTime.Today.AddDays(100);

            TestPersonBuilder builder = TestPersonBuilder.Create()
                // Fælles opsætning
                .WithJobCenter("10101")
                .WithMunicipality("101")
                .WithAge(21, 29)
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddYears(-2), null)
                // Borgerkommunikation
                .InBorgerkommunikation(x => x?.WithBorgerstamdata())
                .InBorgerkommunikation(x => x?.WithCompanyCoreDataAndProductionUnit("12345678", "1234567890"))
                .WithExternalOperatorRun("12345678", "10101", andenAktoerInitialStartDato, andenAktoerInitialSlutDato)
                // VisiteringOgStatus
                .InVisiteringOgStatus(x => x?.WithActivitySupplement(DateTime.Now.AddYears(-1)))
                // Kontaktforloeb
                .InKontaktforloeb(x => x?.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart, moedeStart.AddMinutes(30))))
                .InKontaktforloeb(x => x.WithFrist())
                // Borgerindsats
                // TODO: Sætte op så at borgeren har et abonnement på uddannelsesdatabasen når funktionalliteten er indført
                // JobSearch
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø");
                //.InJobSearch(x => x.WithCv(y => { })); - Virker ikke: IsActive sættes til false

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreateCv());

                // Check at alt er sat korrekt op
                var henvisningerBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.AreEqual(1, henvisningerBefore.ReturnValue.Henvisninger.Count());
                Assert.AreEqual(andenAktoerInitialSlutDato, henvisningerBefore.ReturnValue.Henvisninger.ElementAt(0).SlutDato);

                var aktivitetstillaegBefore = executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                Assert.IsNull(aktivitetstillaegBefore.Result.ReturnValue.Aktivitetstillaeg.ElementAt(0).Slutdato);

                var indkaldelserBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(1, indkaldelserBefore.ReturnValue.Indkaldelser.Count());

                var fristBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
                Assert.AreEqual(Kontaktforloeb.ClientApi.Shared.FriststatusTypeCodeList.AktivFrist, fristBefore.ReturnValue.Frister.ElementAt(0).FriststatusType);

                var cvBefore = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.IsTrue(cvBefore.ReturnValue.CvCoreInfo.IsActive);

                // Act

                // Giv borger status død i BI og afvikl EventPublisher
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync(InsertCitizenBecommingDead);
                var handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Afvent at alle events er håndteret også de videresendte events fra Borgerkommunikation
                //await handle.WaitForAllEventsToComplete(); 

                // Assert

                var henvisningerAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
                Assert.AreEqual(1, henvisningerAfter.ReturnValue.Henvisninger.Count());
                Assert.AreEqual(DateTime.Today, henvisningerAfter.ReturnValue.Henvisninger.ElementAt(0).SlutDato);

                var getAktivitetstillaegAfter = executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                var aktivitetstillaegAfter = getAktivitetstillaegAfter.Result.ReturnValue.Aktivitetstillaeg;
                Assert.AreEqual(1, aktivitetstillaegAfter.Count());
                DateTime? slutdato = aktivitetstillaegAfter.ElementAt(0).Slutdato;
                //Assert.IsNotNull(slutdato); //TODO: Skal med
                //Assert.AreEqual(DateTime.Today, slutdato.Value.Date); //TODO: Skal med

                var indkaldelserAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
                Assert.AreEqual(0, indkaldelserAfter.ReturnValue.Indkaldelser.Count());

                var fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
                Assert.AreEqual(Kontaktforloeb.ClientApi.Shared.FriststatusTypeCodeList.AdministrativtLukketFrist, fristAfter.ReturnValue.Frister.ElementAt(0).FriststatusType);

                //await executor.InJobSearch().RunBatchJob(x => x.JobSearch_HandleDeceasedPersons);
                var cvAfter = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                //Assert.IsFalse(cvAfter.ReturnValue.CvCoreInfo.IsActive); //TODO skal med
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithProfileData()
                .WithStagingDwh()
                .WithRabbitMq()
                .WithBorgerkommunikationDb()
                .WithVisiteringOgStatusDb()
                .WithKontaktforloebDb()
                //.WithBorgerindsatsDb()
                .WithJobSearchDb()
                .WithBorgerkommunikationWebApi()
                .WithVisiteringOgStatusWebApi()
                .WithKontaktforloebWebApi()
                //.WithBorgerindsatsWebApi()
                .WithJobSearchWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithVisiteringOgStatusEventReceiver(StarApplication.Borgerkommunikation)
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation)
                //.WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation)
                .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation);
                //.Build();
        }
    }
}