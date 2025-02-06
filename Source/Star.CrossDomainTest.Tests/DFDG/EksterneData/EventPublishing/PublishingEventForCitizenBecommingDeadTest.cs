using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using static Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext.EksterneDataTestContext;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
    [TestFixture]
    public class PublishingEventForCitizenBecommingDeadTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [Story("TEK-803")]
        [JiraIssue("TEK-3735")]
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
                .InBorgerkommunikation(x => x?.WithMasterData(true))
                .InBorgerkommunikation(x => x?.WithCompanyCoreDataAndProductionUnit("12345678", "1234567890"))
                .WithExternalOperatorRun("12345678", "10101", andenAktoerInitialStartDato, andenAktoerInitialSlutDato)
                // VisiteringOgStatus
                .InVisiteringOgStatus(x => x?.WithEnrollment(ClientCategoryTypeCodeList.Kontanthjaelpsmodtager, DateTime.Now.AddYears(-2)))
                .InVisiteringOgStatus(x => x?.WithAbsence(AbsenceTypeCodeList.FerieMedFeriepengeFeriedagpengeMV, DateTime.Now.AddDays(-5), DateTime.Now.AddDays(5)))
                .InVisiteringOgStatus(x => x?.WithAbsence(AbsenceTypeCodeList.FerieMedFeriepengeFeriedagpengeMV, DateTime.Now.AddDays(30), DateTime.Now.AddDays(35)))
                .InVisiteringOgStatus(x => x?.WithActivitySupplement(DateTime.Now.AddYears(-1)))
                // Kontaktforloeb
                .InKontaktforloeb(x => x?.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart, moedeStart.AddMinutes(30))))
                .InKontaktforloeb(x => x.WithFrist())
                // JobSearch
                .WithPersonName()
                .WithPersonAddress("Vermundsgade", "38", "2100", "København Ø");

            await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

            await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreateCv());

            // Check at alt er sat korrekt op
            var henvisningerBefore = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
            Assert.That(1, Is.EqualTo(henvisningerBefore.ReturnValue.Henvisninger.Count));
            Assert.That(andenAktoerInitialSlutDato, Is.EqualTo(henvisningerBefore.ReturnValue.Henvisninger.ElementAt(0).SlutDato));

            var enrollmentsBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Enrollment.V1.GetEnrollments());
            Assert.That(enrollmentsBefore.ReturnValue.Enrollments.Single().UpdateEnrollmentType, Is.Null);

            var contactGroupBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.GetKontaktgrupper());
            Assert.That(contactGroupBefore.ReturnValue.Kontaktgrupper.Single().Sluttidspunkt, Is.Null);

            var absenceBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            Assert.That(absenceBefore.ReturnValue.Absences.Count(), Is.EqualTo(2));
            Assert.That(absenceBefore.ReturnValue.Absences.First().StartDate.Date, Is.EqualTo(DateTime.Today.AddDays(-5)));
            Assert.That(absenceBefore.ReturnValue.Absences.First().EndDate.Value.Date, Is.EqualTo(DateTime.Today.AddDays(5)));
            Assert.That(absenceBefore.ReturnValue.Absences.Last().StartDate.Date, Is.EqualTo(DateTime.Today.AddDays(30)));
            Assert.That(absenceBefore.ReturnValue.Absences.Last().EndDate.Value.Date, Is.EqualTo(DateTime.Today.AddDays(35)));

            var aktivitetstillaegBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            Assert.That(aktivitetstillaegBefore.ReturnValue.Aktivitetstillaeg.ElementAt(0).Slutdato, Is.Null);

            var indkaldelserBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
            Assert.That(1, Is.EqualTo(indkaldelserBefore.ReturnValue.Indkaldelser.Count));

            var fristBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
            Assert.That(Kontaktforloeb.ClientApi.Shared.FriststatusTypeCodeList.AktivFrist, Is.EqualTo(fristBefore.ReturnValue.Frister.ElementAt(0).FriststatusType));

            var cvBefore = await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.GetCv());
            Assert.That(cvBefore.ReturnValue.CvCoreInfo.IsActive, Is.True);

            // Act

            // Giv borger status død i BI og afvikl EventPublisher
            await executor.InEksterneData().ExecuteDbOperationInStagingAsync(InsertCitizenBecommingDead);
            await executor.InEksterneData().RunBatchJob(x => x.EventPublisherWithBorgerstamdataOpdateretEventV2);

            // Assert

            var henvisningerAfter = await executor.InBorgerkommunikation().AsStar().Call(x => x.AndenAktoerHenvisning.V1.GetAndenAktoerHenvisninger());
            Assert.That(1, Is.EqualTo(henvisningerAfter.ReturnValue.Henvisninger.Count));
            Assert.That(DateTime.Today, Is.EqualTo(henvisningerAfter.ReturnValue.Henvisninger.ElementAt(0).SlutDato));

            var enrollmentsAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Enrollment.V1.GetEnrollments());
            Assert.That(enrollmentsAfter.ReturnValue.Enrollments.Single().UpdateEnrollmentType.RemovalDate.Date, Is.EqualTo(DateTime.Today));

            var contactGroupAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.GetKontaktgrupper());
            Assert.That(contactGroupAfter.ReturnValue.Kontaktgrupper.Single().Sluttidspunkt.Value.Date, Is.EqualTo(DateTime.Today));

            var absenceAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            Assert.That(absenceAfter.ReturnValue.Absences.Count(), Is.EqualTo(1));
            Assert.That(absenceAfter.ReturnValue.Absences.First().StartDate.Date, Is.EqualTo(DateTime.Today.AddDays(-5)));
            Assert.That(absenceAfter.ReturnValue.Absences.First().EndDate.Value.Date, Is.EqualTo(DateTime.Today));
            //Assert.That(absenceAfter.ReturnValue.Absences.Last().StartDate.Date, Is.EqualTo(DateTime.Today.AddDays(30)));
            //Assert.That(absenceAfter.ReturnValue.Absences.Last().EndDate.Value.Date, Is.EqualTo(DateTime.Today.AddDays(35)));

            var aktivitetstillaegAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            Assert.That(1, Is.EqualTo(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg.Count));
            Assert.That(DateTime.Today, Is.EqualTo(aktivitetstillaegAfter.ReturnValue.Aktivitetstillaeg.ElementAt(0).Slutdato.Value.Date));

            var indkaldelserAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V1.GetIndkaldelser());
            Assert.That(0, Is.EqualTo(indkaldelserAfter.ReturnValue.Indkaldelser.Count));

            var fristAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Frist.V1.GetFrist());
            Assert.That(Kontaktforloeb.ClientApi.Shared.FriststatusTypeCodeList.AdministrativtLukketFrist, Is.EqualTo(fristAfter.ReturnValue.Frister.ElementAt(0).FriststatusType));

            await executor.InJobSearch().RunBatchJob(x => x.HandleDeceasedPersons);
            var cvAfter = await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.GetCv());
            Assert.That(cvAfter.ReturnValue.CvCoreInfo.IsActive, Is.False);
        }

        private static IContainerEnvironmentBuilder CreateEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithMockServerDfdg("Simple1")
                .WithBorgerkommunikation()
                .WithVisiteringOgStatus()
                .WithKontaktforloeb()
                .WithEksterneData()
                .WithJobSearch();
        }
    }
}