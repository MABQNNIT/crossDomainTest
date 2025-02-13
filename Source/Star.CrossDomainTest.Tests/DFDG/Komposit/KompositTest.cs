using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.Framework.ErrorHandling;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Komposit;

public class KompositTest : ReusableEnvironmentTestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO"), Ignore("To improve pipeline performance")]
    public async Task Komposit_GetAllCodeLists_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment);

        var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllCodeLists());
        result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO"), Ignore("To improve pipeline performance")]
    public async Task Komposit_GetAllErrorCodes_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
        {
            var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllErrorCodeList());
            result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
        }
    }

    [Test, Owner(Team.Kontaktforloeb)]
    [JiraIssue("TODO")]
    public async Task CreateEnrollment_WithJobtargets()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager();

        Guid identifier = Guid.NewGuid();

        var jobTarget1 = new Star.Komposit.ClientApi.V1.Enrollment.JobTargetDto(
            aliasIdentifier: identifier,
            conceptUriDa: "Tekst",
            hasEducation: false,
            monthsOfExperience: 12,
            yearLastUsed: 2024
            );

        var jobTarget2 = new Star.Komposit.ClientApi.V1.Enrollment.JobTargetDto(
            aliasIdentifier: identifier,
            conceptUriDa: "Tekst 2",
            hasEducation: false,
            monthsOfExperience: 12,
            yearLastUsed: 2023
            );

        var jobs = new List<Star.Komposit.ClientApi.V1.Enrollment.JobTargetDto>
        {
            jobTarget1,
            jobTarget2
        };

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        var request = new Star.Komposit.ClientApi.V1.Enrollment.CreateEnrollmentRequestDto(
            businessEventDate: DateTime.Now,
            jobTargets: jobs,
            clientCategoryTypeIdentifier: Star.Komposit.ClientApi.Shared.ClientCategoryTypeCodeList.Dagpengemodtager,
            currentUnemploymentStatusTypeIdentifier: Star.Komposit.ClientApi.Shared.CurrentUnemploymentStatusTypeCodeList.FuldLedig,
            enrollmentIdentifier: identifier,
            enrollmentDate: DateTime.Now
            );

        const int onlyUnemploymentFundOrStarError = 100046;
        await executor.InKomposit().AsJobCenter().ExpectErrorCode(onlyUnemploymentFundOrStarError, x => x.Enrollment.V1.CreateEnrollment(request));
    }

    protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithMockServerDfdg("Simple1")
            .WithKomposit()
            .WithJobSearch()
            .WithVisiteringOgStatus()
            .WithKontaktforloeb()
            .WithEksternKommunikation()
            .WithBorgerkommunikation()
            .WithEksterneData()
            .WithVirksomhedsindsats()
            .WithYdelsesudstilling()
            .WithBorgerindsats()
            .WithTaxonomy()
            .WithMatch();
    }
}