using Star.JobSearch.ClientApi.V3.Cv;
using Star.Kontaktforloeb.ClientApi.Shared;
using Star.Kontaktforloeb.ClientApi.V1.Frist;
using Star.VisiteringOgStatus.ClientApi.V1.Aktivitetstillaeg;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForCprChangedTest
    {
        [Test]
        // [TestCaseNumber(11111)]
        public async Task PublishBorgerstamdataOpdateretEvent_WithCprChange_ExpectAccessToPersonsCvWithNewCpr()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder();
            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                // VisiteringOgStatus
                .InVisiteringOgStatus(x => x?.WithActivitySupplement(DateTime.Now.AddYears(-1)))
                // Kontaktforløb
                .InKontaktforloeb(x => x.WithFrist())
                // JobSearch
                .WithDefaultCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                Guid rehabiliteringsforloebId = Guid.NewGuid();
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(rehabiliteringsforloebId));

                // Check at alt er sat korrekt op

                var aktivitetstillaegBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                Assert.IsNull(aktivitetstillaegBefore.ReturnValue.Aktivitetstillaeg.ElementAt(0).Slutdato);

                var fristBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
                Assert.IsNotNull(fristBefore.ReturnValue.Frister);

                var cvBeforeUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvBeforeUpdate.ReturnValue);

                // Opdatér CPR i BI og afvikl EventPublisher
                string oldCivilRegistrationIdentifier = executor.TestPerson.CivilRegistrationIdentifier;
                string newCivilRegistrationIdentifier = executor.SwitchCpr();
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, _) => InsertCprChange(oldCivilRegistrationIdentifier, newCivilRegistrationIdentifier, db));
                IBatchJobResult handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Check håndtering af aktivitetstillæg
                executor.SetCpr(oldCivilRegistrationIdentifier);
                var aktivitetstillaegAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                Assert.IsNotNull(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg);
                Guid aktivitetstillaegId = aktivitetstillaegBefore.ReturnValue.Aktivitetstillaeg.ElementAt(0).AktivitetstillaegId;
                UpdateAktivitetstillaegRequestDto updateAktivitetstillaeg = new(true, "kommentar", DateTime.Now.AddYears(-1), DateTime.Today);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.UpdateAktivitetstillaeg(aktivitetstillaegId, updateAktivitetstillaeg));
                });

                executor.SetCpr(newCivilRegistrationIdentifier);
                aktivitetstillaegAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                Assert.IsNotNull(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg);
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.UpdateAktivitetstillaeg(aktivitetstillaegId, updateAktivitetstillaeg));

                // Check håndtering af frist
                executor.SetCpr(oldCivilRegistrationIdentifier);
                var fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
                Assert.IsNotNull(fristAfter.ReturnValue.Frister);
                Guid fristId = fristAfter.ReturnValue.Frister.ElementAt(0).FristId;
                UpdateFristRequestDto updateFrist = new("Kommentar", null, DateTime.Now.AddDays(10), FriststatusTypeCodeList.AktivFrist);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.UpdateFrist(fristId, updateFrist));
                });

                executor.SetCpr(newCivilRegistrationIdentifier);
                fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
                Assert.IsNotNull(fristAfter.ReturnValue.Frister);
                await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.UpdateFrist(fristId, updateFrist));

                // Check håndtering af CV
                executor.SetCpr(oldCivilRegistrationIdentifier);
                var cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvAfterUpdate.ReturnValue);
                CreateCvReferenceRequestDto cvReference = new("Reference titel", new Uri("https://www.test.dk"));
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCvReference(cvReference));
                });
                
                executor.SetCpr(newCivilRegistrationIdentifier);
                cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv());
                Assert.NotNull(cvAfterUpdate.ReturnValue);
                await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCvReference(cvReference));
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
                .WithBorgerindsatsDb()
                .WithJobSearchDb()
                .WithVisiteringOgStatusWebApi()
                .WithKontaktforloebWebApi()
                .WithBorgerindsatsWebApi()
                .WithJobSearchWebApi()
                .WithBorgerkommunikationEventReceiver(StarApplication.EksterneData)
                .WithVisiteringOgStatusEventReceiver(StarApplication.Borgerkommunikation)
                .WithKontaktforloebEventReceiver(StarApplication.Borgerkommunikation)
                .WithBorgerindsatsEventReceiver(StarApplication.Borgerkommunikation)
                .WithJobSearchEventReceiver(StarApplication.Borgerkommunikation)
                .WithEksterneDataEventPublisher();
        }
    }
}