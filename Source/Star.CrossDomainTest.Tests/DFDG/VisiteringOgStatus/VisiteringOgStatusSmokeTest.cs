using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using Star.VisiteringOgStatus.ClientApi.V1.Absence;
using Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration;

namespace Star.CrossDomainTest.Tests.DFDG.VisiteringOgStatus
{
    public class VisiteringOgStatusSmokeTest : TestBase
    {
        [Test, Owner(Team.Kontaktforloeb)]
        [JiraIssue("TODO")]
        public async Task VisiteringOgStatusSimpleTest()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager();

            await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
            {
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.CodeLists.V1.GetCodeLists());
                await executor.InVisiteringOgStatus().AsStar().Call(x => x.Aktivitetstillaeg.V1.GetAktivitetstillaeg());
            }
        }

        [Test, Owner(Team.Kontaktforloeb)]
        [JiraIssue("TODO")]
        public async Task CreateIllnessRegistration()
        {
            IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

            ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.DataCatalog.GetDagpengeModtager()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(30));

            await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

            var createAbsenceRequest = new CreateAbsenceRequestDto(
                notificationDate: DateTime.Now,
                absenceIdentifier: Guid.NewGuid(),
                (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList?)AbsenceCauseTypeCodeList.Ikke_relevant,
                "Kommentar på mindst 20 tegn",
                (Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList)AbsenceTypeCodeList.Sorgorlov,
                DateTime.Now.AddDays(14),
                DateTime.Now);

            //TODO: Call as JobCenter
            await executor.InVisiteringOgStatus().AsStar().Call(x => x.Absence.V1.CreateAbsence(createAbsenceRequest));

            UpdateEnrollmentTypeDto updateEnrollment = new UpdateEnrollmentTypeDto(
                removalDate: DateTime.Now.AddDays(-10),
                removalCauseTypeIdentifier: Star.VisiteringOgStatus.ClientApi.Shared.CauseTypeCodeList.Sygdom
                );

            CreateIllnessRegistrationRequestDto illnessRequest =
                new CreateIllnessRegistrationRequestDto(
                    updateEnrollmentType: updateEnrollment,
                    notificationDate: DateTime.Now.AddDays(-10),
                    employer: new Star.VisiteringOgStatus.ClientApi.V1.IllnessRegistration.EmployerDto("12345678", "1234567890"),
                    absenceIdentifier: Guid.NewGuid(),
                    absenceCauseType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceCauseTypeCodeList.AfslutningEfter60Dage,
                    absenceComment: "En rask sygemelding",
                    absenceType: Star.VisiteringOgStatus.ClientApi.Shared.AbsenceTypeCodeList.SygdomSygemelding,
                    currentUnemploymentStatusType: Star.VisiteringOgStatus.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.FuldLedig,
                    endDate: DateTime.Now.AddDays(10),
                    startDate: DateTime.Now.AddDays(-10)
                    );

            //TODO: Call as JobCenter
            _ = await executor.InVisiteringOgStatus().AsStar().Call(x => x.IllnessRegistration.V1.CreateIllnessRegistration(illnessRequest));
        }


        private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
        {
            return ContainerEnvironmentBuilderFactory.CreateEmpty()
                .WithVisiteringOgStatus();
        }
    }
}
