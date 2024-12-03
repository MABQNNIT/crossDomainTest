using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.OioTypes.SimpleTypes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.ClientApi.V2.Joboenske;
using Star.JobSearch.ClientApi.V3.Cv;
using Star.Kontaktforloeb.ClientApi.Shared;
using PlanVersionHaendelsesTypeCodeList = Star.Borgerindsats.ClientApi.Shared.PlanVersionHaendelsesTypeCodeList;

namespace Star.CrossDomainTest.Tests.DFDG.VisiteringOgStatus
{
    public class ContactGroupTest : TestBase
    {
        [Test, Owner(Team.Plan)]
        [JiraIssue("TEK-3421")]
        public async Task Citizen_ChangeContactGroup_ExpectSeveralEffects()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder().WithBorgerindsats().WithKontaktforloeb().WithJobSearch();

            Guid indkaldelseIdentifier = Guid.NewGuid();
            DateTime moedeStart = DateTime.Now.AddDays(10);

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .InVisiteringOgStatus(x => x.WithAbsence(DateTime.Now.AddDays(-20), null, null, AbsenceTypeCodeList.Deltidsbeskaeftigelse))
                .InKontaktforloeb(x => x?.WithCustomIndkaldelse(y => y.WithIdentifier(indkaldelseIdentifier)
                    .WithOprindeligeIndkaldendeMyndighed(Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.JobCenter, 10101)
                    .WithMoedeTid(moedeStart, moedeStart.AddMinutes(30))
                    .WithSamtaleType(Star.Kontaktforloeb.CodeLists.SamtaleTypeCodeList.CVSamtale)));

            await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

            await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());

            // TODO Indsæt følgende kode og lav PersonContactData
            //await executor.InJobSearch().ExecuteDbOperationInDatabaseAsync(db => JobSearchTestContext.InsertConceptUriDa(db));
            // Indsæt create PersonContactData her
            //var response = await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreateCv());
            //await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreateEducation());
            //JoboenskeDtoBase body = new JoboenskeDtoBase(null, "http://data.star.dk/esco/occupation/88f9ea64-3b98-4a98-b0a9-dde1208e1768", true, 10, 2020);
            //await executor.InJobSearch().AsStar().Call(x => x.Joboenske.V2.CreateJoboenske(body));
            //await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreateJobCondition());
            //await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.CreatePreviousJobExperience());
            //Guid cvIdentifier = response.ReturnValue;
            //UpdateCvAvailabilityRequestDto request = new UpdateCvAvailabilityRequestDto(Star.JobSearch.ClientApi.Shared.CvAvailabilityTypeCodeList.TilgaengeligForSoegning, cvIdentifier);
            //await executor.InJobSearch().AsStar().Call(x => x.Cv.V3.UpdateCvAvailability(request));

            // Check at alt er sat korrekt op
            var absencesBefore = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            var absenceBefore = absencesBefore.ReturnValue.Absences.Single();
            Assert.That(absenceBefore.AbsenceType, Is.EqualTo(Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.Deltidsbeskaeftigelse));
            Assert.That(absenceBefore.EndDate, Is.Null);

            var historicBookingsBefore = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V2.GetBookingHistory());
            var historicBookingBefore = historicBookingsBefore.ReturnValue.BookingHistory.Single();
            Assert.That(historicBookingBefore.MeetingCancellationCause, Is.Null);

            var minplanversionerBefore = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversionerBefore.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversionerBefore.ReturnValue.MinPlanVersioner.Single().PlanVersionHaendelsestyper.Single(), Is.EqualTo(PlanVersionHaendelsesTypeCodeList.NyPlan));
            Assert.That(minplanversionerBefore.ReturnValue.MinPlanVersioner.Single().Status.ErValid, Is.True);

            // TODO Indsæt følgende kode
            //var cvBefore = await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.GetCvAvailability());
            //Assert.That(cvBefore.ReturnValue.CvAvailability.CvAvailabilityType, Is.EqualTo(Star.JobSearch.ClientApi.Shared.CvAvailabilityTypeCodeList.TilgaengeligForSoegning));

            // Act
            await executor.InVisiteringOgStatus().AsStar().Call(x => x.PersonVisitering.V1.CreateKontaktgruppe());

            // Assert
            var absencesAfter = await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.GetAbsence());
            var absenceAfter = absencesAfter.ReturnValue.Absences.Single();
            Assert.That(absenceAfter.AbsenceType, Is.EqualTo(Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.Deltidsbeskaeftigelse));
            Assert.That(absenceAfter.EndDate!.Value.Date, Is.EqualTo(DateTime.Today));

            var historicBookingsAfter = await executor.InKontaktforloeb().AsStar().Call(x => x.Indkaldelse.V2.GetBookingHistory());
            Assert.That(historicBookingsAfter.ReturnValue.BookingHistory.Count, Is.EqualTo(2));
            var historicBookingAfter = historicBookingsAfter.ReturnValue.BookingHistory.First();
            Assert.That(historicBookingAfter.MeetingCancellationCause, Is.EqualTo(AflysningsaarsagTypeCodeList.MyndighedAflyserSamtalen));

            var minplanversionerAfter = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            Assert.That(1, Is.EqualTo(minplanversionerAfter.ReturnValue.MinPlanVersioner.Count));
            Assert.That(minplanversionerAfter.ReturnValue.MinPlanVersioner.Single().Status.ErValid, Is.False);

            // TODO Indsæt følgende kode
            //var cvBefore = await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.Cv.V3.GetCvAvailability());
            //Assert.That(cvBefore.ReturnValue.CvAvailability.CvAvailabilityType, Is.EqualTo(Star.JobSearch.ClientApi.Shared.CvAvailabilityTypeCodeList.IkkeTilgaengeligForSoegning));
        }

        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithMockServerDfdg("Simple1")
                .WithVisiteringOgStatus();
        }
    }
}
