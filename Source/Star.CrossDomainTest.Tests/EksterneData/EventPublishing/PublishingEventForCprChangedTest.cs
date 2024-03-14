using Newtonsoft.Json.Linq;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using Star.JobSearch.ClientApi.V3.Cv;
using Star.Kontaktforloeb.ClientApi.V1.Frist;
using Star.VisiteringOgStatus.ClientApi.V1.Aktivitetstillaeg;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext.EksterneDataTestContext;
using OrganisationTypeCodeList = Star.EksternKommunikation.ClientApi.Shared.OrganisationTypeCodeList;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForCprChangedTest
    {
        [Test]
        // [TestCaseNumber(70109)]
        public async Task PublishBorgerstamdataOpdateretEvent_WithCprChange_ExpectAccessToPersonsCvWithNewCpr()
        {
            IContainerEnvironmentBuilder environmentBuilder = CreateEnvironmentBuilder()
            .WithMockServerWebHook("Success"); //webhook index [0]

            const string jobcenterId = "53000";
            const string systemName = "System 0";
            const EksternKommunikation.ClientApi.Shared.ClientSystemTypeCodeList clientSystem = EksternKommunikation.ClientApi.Shared.ClientSystemTypeCodeList.DFDG;

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager(jobCenter: jobcenterId, municipality: "530")
                // VisiteringOgStatus
                .InVisiteringOgStatus(x => x?.WithActivitySupplement(DateTime.Now.AddYears(-1)))
                // Kontaktforløb
                .InKontaktforloeb(x => x.WithFrist())
                // JobSearch
                .WithDefaultCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                string baseUrl = executor.Environment.Webhooks[0].ToDockerHttpEndpoint();
                var createRequestSystem = new CreateAbonnerendeSystemRequestDto(baseUrl, clientSystem, systemName);
                Guid systemIdentifier = (await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.CreateAbonnerendeSystem(createRequestSystem))).ReturnValue;

                await CreateSubscription(jobcenterId, EntityTypeCodeList.Cprskift, executor, systemIdentifier);

                Guid rehabiliteringsforloebId = Guid.NewGuid();
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.CreateRehabiliteringsforloeb(rehabiliteringsforloebId));

                IServiceCallResult<Guid> serviceCallResult1 = await executor.InYdelsesudstilling().AsStar().Call(x => x.Feriedagpenge.V1.CreateFeriedagpengeperiode());
                Guid feriedagpengeId = serviceCallResult1.ReturnValue;

                // Hent aktivitetstillaegId som skal bruges senere
                var aktivitetstillaegBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
                Assert.IsNull(aktivitetstillaegBefore.ReturnValue.Aktivitetstillaeg.ElementAt(0).Slutdato);
                Guid aktivitetstillaegId = aktivitetstillaegBefore.ReturnValue.Aktivitetstillaeg.ElementAt(0).AktivitetstillaegId;

                // Opdatér CPR i BI og afvikl EventPublisher
                string oldCivilRegistrationIdentifier = executor.TestPerson.CivilRegistrationIdentifier;
                string newCivilRegistrationIdentifier = executor.SwitchCpr().Value;
                await executor.InEksterneData().ExecuteDbOperationInStagingAsync((db, _) => InsertCprChange(oldCivilRegistrationIdentifier, newCivilRegistrationIdentifier, db));
                IBatchJobResult handle = await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

                // Check kald til VisiteringOgStatus
                var aktivitetstillaegAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg(oldCivilRegistrationIdentifier));
                Assert.IsNotNull(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg);
                UpdateAktivitetstillaegRequestDto updateAktivitetstillaeg = new(true, "kommentar", DateTime.Now.AddYears(-1), DateTime.Today);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.UpdateAktivitetstillaeg(oldCivilRegistrationIdentifier, aktivitetstillaegId, updateAktivitetstillaeg));
                });

                aktivitetstillaegAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg(newCivilRegistrationIdentifier));
                Assert.IsNotNull(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg);
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.UpdateAktivitetstillaeg(newCivilRegistrationIdentifier, aktivitetstillaegId, updateAktivitetstillaeg));

                // Check kald til Kontaktforloeb
                var fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist(oldCivilRegistrationIdentifier));
                Assert.IsNotNull(fristAfter.ReturnValue.Frister);
                Guid fristId = fristAfter.ReturnValue.Frister.ElementAt(0).FristId;
                UpdateFristRequestDto updateFrist = new("Kommentar", null, DateTime.Now.AddDays(10), Kontaktforloeb.ClientApi.Shared.FriststatusTypeCodeList.AktivFrist);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.UpdateFrist(oldCivilRegistrationIdentifier, fristId, updateFrist));
                });

                fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist(newCivilRegistrationIdentifier));
                Assert.IsNotNull(fristAfter.ReturnValue.Frister);
                await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.UpdateFrist(newCivilRegistrationIdentifier, fristId, updateFrist));

                // Check kald til Borgerindsats
                var rehabiliteringsforloeb = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.GetRehabiliteringsforloeb(oldCivilRegistrationIdentifier, rehabiliteringsforloebId));
                Assert.NotNull(rehabiliteringsforloeb.ReturnValue);
                UpdateRehabiliteringsforloebRequestDto updateRehabiliteringsforloeb = new("Kommentar", null, Borgerindsats.ClientApi.Shared.RehabiliteringsforloebStatusCodeList.ForloebAfsluttet);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.UpdateRehabiliteringsforloeb(oldCivilRegistrationIdentifier, rehabiliteringsforloebId, updateRehabiliteringsforloeb));
                });

                rehabiliteringsforloeb = await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.GetRehabiliteringsforloeb(newCivilRegistrationIdentifier, rehabiliteringsforloebId));
                Assert.NotNull(rehabiliteringsforloeb.ReturnValue);
                await executor.InBorgerindsats().AsStar().Call(x => x.Rehabiliteringsforloeb.V1.UpdateRehabiliteringsforloeb(newCivilRegistrationIdentifier, rehabiliteringsforloebId, updateRehabiliteringsforloeb));

                // Check kald til JobSearch
                var cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv(oldCivilRegistrationIdentifier));
                Assert.NotNull(cvAfterUpdate.ReturnValue);
                CreateCvReferenceRequestDto cvReference = new("Reference titel", new Uri("https://www.test.dk"));
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCvReference(oldCivilRegistrationIdentifier, cvReference));
                });

                cvAfterUpdate = await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.GetCv(newCivilRegistrationIdentifier));
                Assert.NotNull(cvAfterUpdate.ReturnValue);
                await executor.InJobSearch().AsCitizen().Call(x => x.Cv.V3.CreateCvReference(newCivilRegistrationIdentifier, cvReference));

                // Check kald til Ydelsesudstilling
                var feriedagpengeperiode = await executor.InYdelsesudstilling().AsStar().Call(x => x.Feriedagpenge.V1.GetFeriedagpengeperiode(oldCivilRegistrationIdentifier, DateTime.Today.Year));
                Assert.NotNull(feriedagpengeperiode.ReturnValue);
                Assert.ThrowsAsync<ServiceCallFailedException>(async () =>
                {
                    await executor.InYdelsesudstilling().AsStar().Call(x => x.Feriedagpenge.V1.DeleteFeriedagpengeperiode(oldCivilRegistrationIdentifier, feriedagpengeId));
                });

                feriedagpengeperiode = await executor.InYdelsesudstilling().AsStar().Call(x => x.Feriedagpenge.V1.GetFeriedagpengeperiode(newCivilRegistrationIdentifier, DateTime.Today.Year));
                Assert.NotNull(feriedagpengeperiode.ReturnValue);
                await executor.InYdelsesudstilling().AsStar().Call(x => x.Feriedagpenge.V1.DeleteFeriedagpengeperiode(newCivilRegistrationIdentifier, feriedagpengeId));

                // Check kald til EksternKommunikation
                var beskeder = await executor.InEksternKommunikation().AsStar().Call(x => x.Besked.V1.GetBeskeder(oldCivilRegistrationIdentifier, DateTime.Now.AddDays(-20), DateTime.Now.AddDays(-10), EksternKommunikation.ClientApi.Shared.EntityTypeCodeList.CvStatus, 10));
                Assert.NotNull(beskeder.ReturnValue);

                beskeder = await executor.InEksternKommunikation().AsStar().Call(x => x.Besked.V1.GetBeskeder(newCivilRegistrationIdentifier, DateTime.Now.AddDays(-20), DateTime.Now.AddDays(-10), EksternKommunikation.ClientApi.Shared.EntityTypeCodeList.CvStatus, 10));
                Assert.NotNull(beskeder.ReturnValue);

                await executor.InCustomMockServer(executor.Environment.Webhooks[0]).Verify(x =>
                {
                    x.Requests.Count.Should().Be(1);
                    x.Requests.Single().WasMatched.Should().BeTrue();
                    x.Requests.Single().Request.Method.Should().Be(HttpMethod.Post.ToString());

                    JObject bodyJson = JObject.Parse(x.Requests.Single().Request.Body);
                    //Assert.AreEqual((int)IndkaldelseshaendelseTypeCodeList.Aflyst, (int)bodyJson["Body"]["Indkaldelsehaendelsestype"]);

                    //AssertMetadataInIndkaldelseWsbSentToJobcenter(executor, bodyJson, jobcenterId, indkaldelseId, ChangeTypeCodeList.Delete);
                });
            }
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithBorgerindsats()
                .WithJobSearch()
                .WithEksternKommunikation()
                .WithBorgerkommunikation()
                .WithEksterneData()
                .WithKontaktforloeb()
                .WithVisiteringOgStatus()
                .WithYdelsesudstilling();
        }

        private static async Task CreateSubscription(string jobcenterId, EntityTypeCodeList entityType, TestExecutor executor, Guid systemIdentifier)
        {
            var createRequestTilladtSystemAbonnement = new CreateTilladtSystemAbonnementRequestDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Beskedtype.V1.CreateTilladtSystemAbonnement(createRequestTilladtSystemAbonnement));

            List<SyncAbonnementDto> subscriptions = new List<SyncAbonnementDto>
            {
                new SyncAbonnementDto(entityType, jobcenterId, OrganisationTypeCodeList.JobCenter, null, DateTime.Today, "/webhook")
            };
            var createRequestAbonnement = new SyncAbonnementRequestDto(subscriptions, systemIdentifier);
            await executor.InEksternKommunikation().AsStar().Call(x => x.Abonnement.V1.SyncAbonnementer(createRequestAbonnement));
        }
    }
}