using FluentAssertions.Common;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.EksternKommunikation.ClientApi.V1.Abonnement;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.JobSearch.DomainModel.Ankiro;
using Star.VisiteringOgStatus.BusinessLogic.Features.Commands.IllnessRegistration.CreateIllnessRegistration;
using Star.VisiteringOgStatus.ClientApi.V1.Absence;
using Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration;
using Star.VisiteringOgStatus.ClientApi.V1.PersonVisitering;
using Star.VisiteringOgStatus.ClientApi.V2.VisiteringOgStatusStatus;
using Star.VisiteringOgStatus.DomainModel.Models.Occupation;

namespace Star.CrossDomainTest.Tests.DFDG.VisiteringOgStatus
{
    public class VisiteringOgStatusSmokeTest : TestBase
    {
        [Test]
        [JiraIssue("TODO")]
        public async Task VisiteringOgStatusSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            }
        }

        [Test]
        [JiraIssue("TODO")]
        public async Task CreateIllnessRegistration()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(30));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var createAbsenceRequest = new CreateAbsenceRequestDto(notificationDate: DateTime.Now, (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList?)AbsenceCauseTypeCodeList.Ikke_relevant, "Kommentar på mindst 20 tegn", (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList)AbsenceTypeCodeList.Sorgorlov, DateTime.Now.AddDays(14), DateTime.Now);
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Absence.V1.CreateAbsence(createAbsenceRequest));

                UpdateEnrollmentTypeDto updateEnrollment = new UpdateEnrollmentTypeDto(
                    removalDate: DateTime.Now.AddDays(-10),
                    removalCauseTypeIdentifier: Star.VisiteringOgStatus.ClientApi.Shared.CauseTypeCodeList.Sygdom
                    );

                CreateIllnessRegistrationRequestDto illnessRequest =
                    new CreateIllnessRegistrationRequestDto(
                        cancelEnrollmentType: updateEnrollment,
                        notificationDate: DateTime.Now.AddDays(-10),
                        absenceCauseType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList.AfslutningEfter60Dage,
                        absenceComment: "En rask sygemelding",
                        absenceType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.SygdomSygemelding,
                        currentUnemploymentStatusType: Star.VisiteringOgStatus.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.IkkeLedig,
                        endDate: DateTime.Now.AddDays(10),
                        startDate: DateTime.Now.AddDays(-10),
                        company: null
                        );

                var illnessRegistration = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.IllnessRegistration.V1.CreateIllnessRegistration(illnessRequest));
            }
        }

                [Test]
        [JiraIssue("TODO")]
        [Ignore("work in progress")]
        public async Task Der_registreres_et_fravaer_paa_en_borger_som_resulterer_i_en_fritagelse()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();
            // .WithJobSearch();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var createAbsenceRequest = new CreateAbsenceRequestDto(notificationDate: DateTime.Now, (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList?)AbsenceCauseTypeCodeList.Ikke_relevant, "Kommentar på mindst 20 tegn", (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList)AbsenceTypeCodeList.FerieMedFeriepengeFeriedagpengeMV, DateTime.Now.AddDays(14), DateTime.Now);
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Absence.V1.CreateAbsence(createAbsenceRequest));
                //await executor.InJobSearch().AsJobCenter().Call(x => x.Joblog.V1.());
                var kontaktgrupper = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.PersonVisitering.V1.GetKontaktgrupper());
                var personkategorier = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.PersonVisitering.V1.GetPersonkategorier());
                personkategorier.ReturnValue.Should().NotBeNull();
                personkategorier.ReturnValue.Personkategorier.Should().BeEmpty();

                // cv.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(10100);

            }
        }

        [Test]
        [JiraIssue("TODO")]
        [Ignore("work in progress")]
        public async Task BorgerHarFravaer43_ErFritagetForIntensivIndsats_KanFremsoegesMedCvMedKriterietOmfattetAfMindreIntensivIndsats_ExpectOK()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder()
             .WithKontaktforloeb()
             .WithJobSearch();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .WithDefaultCv();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var createAbsenceRequest = new CreateAbsenceRequestDto(notificationDate: DateTime.Now, (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList?)AbsenceCauseTypeCodeList.Ikke_relevant, "Kommentar på mindst 20 tegn", (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList)AbsenceTypeCodeList.PaaVejPaaEfterloenFleksydelseIndenFor6Uger, DateTime.Now.AddDays(14), DateTime.Now);
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Absence.V1.CreateAbsence(createAbsenceRequest));
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.VisiteringOgStatusStatus.V2.GetPersonExemptions());

                // cv.ReturnValue.CvProfile.JobcenterInfo.JobcenterId.Should().Be(10100);

            }
        }

        

        [Test]
        [JiraIssue("TODO")]
        [Ignore("work in progress - afventer at Raskmelding virker")]
        public async Task CitizenWithIllnessRegistration_MakesIllnessRecovery_ExpectSameStatusAsBeforeIllness()
        {
            // En sygemeldt borger raskmelder sig (Test case 1005.17.42.TC-11)

            // En borger sygemelder sig og siden raskmelder han sig
            
            // Raskmelding med en fremtidig dato
            // Indkaldelser til opfølgningssamtaler skal lukkes
            // Borger skal have samme tilstand som inden sygemeldingen

            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(30));

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                var createAbsenceRequest = new CreateAbsenceRequestDto(notificationDate: DateTime.Now, (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList?)AbsenceCauseTypeCodeList.Ikke_relevant, "Kommentar på mindst 20 tegn", (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList)AbsenceTypeCodeList.Sorgorlov, DateTime.Now.AddDays(14), DateTime.Now);
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.Absence.V1.CreateAbsence(createAbsenceRequest));

                UpdateEnrollmentTypeDto updateEnrollment = new UpdateEnrollmentTypeDto(
                    removalDate: DateTime.Now.AddDays(-10),
                    removalCauseTypeIdentifier : Star.VisiteringOgStatus.ClientApi.Shared.CauseTypeCodeList.Sygdom
                    );

                CreateIllnessRegistrationRequestDto illnessRequest =
                    new CreateIllnessRegistrationRequestDto(
                        cancelEnrollmentType: updateEnrollment,
                        notificationDate: DateTime.Now.AddDays(-10),
                        absenceCauseType : Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList.AfslutningEfter60Dage,
                        absenceComment: "En rask sygemelding",
                        absenceType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.SygdomSygemelding,
                        currentUnemploymentStatusType : Star.VisiteringOgStatus.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.IkkeLedig,
                        endDate: DateTime.Now.AddDays(10),
                        startDate: DateTime.Now.AddDays(-10),
                        company : null
                        );

                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.VisiteringOgStatusStatus.V2.GetPersonVisiteringOgStatusStatus());
                var illnessRegistration = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.IllnessRegistration.V1.CreateIllnessRegistration(illnessRequest));

                Guid empytyContactGroupIdentifer = new Guid();

                Guid illnessIdentifer = illnessRegistration.CorrelationId;

                ContactGroupDto contactGroupDto = new ContactGroupDto(
                    correctionComment: "Dette er en berigtigelseskommentar",
                    eventTime : DateTime.Now,
                    contactGroupIdentifier : empytyContactGroupIdentifer,
                    contactGroupType: Star.VisiteringOgStatus.ClientApi.Shared.ContactGroupTypeCodeList.Dagpengemodtager,
                    endDate : null,
                    startDate: DateTime.Now
                    );

                Guid identifier = new Guid();

                JobPreferenceDto jobTarget1 = new JobPreferenceDto(
                    aliasIdentifier : identifier,
                    conceptUriDa : "Tekst",
                    hasEducation : false,
                    monthsOfExperience : 12,
                    yearsLastUsed : 2024
                    );

                JobPreferenceDto jobTarget2 = new JobPreferenceDto(
                    aliasIdentifier: identifier,
                    conceptUriDa: "Tekst 2",
                    hasEducation: false,
                    monthsOfExperience: 12,
                    yearsLastUsed: 2023
                    );

                List<JobPreferenceDto> jobs = new List<JobPreferenceDto>() 
                { 
                    jobTarget1, 
                    jobTarget2 
                };


                Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration.EnrollmentDto enrollmentDto = new Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration.EnrollmentDto(
                    jobTargets: jobs,

                    currentUnemploymentStatus : Star.VisiteringOgStatus.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.FuldLedig,
                    clientCategory : Star.VisiteringOgStatus.ClientApi.Shared.ClientCategoryTypeCodeList.Dagpengemodtager,
                    enrollmentDate : DateTime.Now.AddDays(1)
                 );

                IllnessRegistrationBaseDto illnessRequest2 = new IllnessRegistrationBaseDto(
                    cancelEnrollmentType : updateEnrollment,
                    notificationDate: DateTime.Now.AddDays(-10),
                    absenceCauseType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList.AfslutningEfter60Dage,
                    absenceComment: "En rask sygemelding",
                    absenceType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.SygdomSygemelding,
                    currentUnemploymentStatusType: Star.VisiteringOgStatus.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.IkkeLedig,
                    endDate: DateTime.Now.AddDays(5),
                    startDate: DateTime.Now.AddDays(-10),
                    company: null
                 );

                CreateRecoveryRequestDto recoveryRequest = new CreateRecoveryRequestDto(
                    contactGroupDto,
                    illnessRegistration: illnessRequest2,
                    enrollment: enrollmentDto);
                await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.IllnessRegistration.V1.CreateRecovery(illnessIdentifer, recoveryRequest));

                //var pse = response.Exemptions.ToList();
                //Assert.AreEqual(0, pse.Count);

                //var fritagelser = await executor.InVisiteringOgStatus().AsJobCenter().Call(x => x.VisiteringOgStatusStatus.V2.GetPersonExemptions());
                //Assert.AreEqual(1, fritagelser.ReturnValue.Exemptions.Count());
                //Assert.AreEqual(PersonExemptTypeCodeList.CVSoegbarhed, fritagelser.ReturnValue.Exemptions.First());

                //await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());
                //var visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatus());
                //Assert.AreEqual(ContactGroupTypeCodeList.Fleksjobvisiteret, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);

                //visitation = await executor.InVisiteringOgStatus().AsStar().Call(x => x.VisiteringOgStatusStatus.V1.GetPersonVisiteringOgStatusStatues());
                //Assert.AreEqual(ContactGroupTypeCodeList.Fleksjobansat, visitation.ReturnValue.Kontaktgrupper.First().KontaktgruppeType);

                /*
                 * // Assert
            executor.AsJobCenter().ExpectErrorCode(ExceptionManager.Code.IC_NEW_CONTACTGROUP_REQUIRED, x => x.IllnessRegistration.V1.CreateRecovery(new CreateRecoveryRequestDto
            {
                IllnessRegistration = new IllnessRegistrationBaseDto
                {
                    StartDate = absenceStart,
                    EndDate = DateTime.Now.AddDays(-2),
                    AbsenceType = AbsenceTypeCodeList.SygdomSygemelding,
                    AbsenceComment = "Raskmelding fra IntTest",
                    AbsenceCauseType = AbsenceCauseTypeCodeList.RaskmeldtFraForvaltningen,
                    NotificationDate = DateTime.Now,
                },
                Enrollment = new Controllers.IllnessRegistration.V1.Dtos.EnrollmentDto
                {
                    ClientCategory = ClientCategoryTypeCodeList.Dimittend,
                    EnrollmentDate = DateTime.Now,
                    CurrentUnemploymentStatus = CurrentUnemploymentStatusTypeCodeList.FuldLedig,
                    JobTargets =
                    [
                        new() {
                            ConceptUriDa = conceptUriDa,
                            AliasIdentifier = null,
                            HasEducation = true,
                            MonthsOfExperience = 10,
                            YearsLastUsed = 2015
                        }
                    ]
                }
            }, absenceIdentifier, executor.TestPerson.Cpr));
                */
            }
        }


        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.Create()
                .WithVisiteringOgStatus();
        }
    }
}
