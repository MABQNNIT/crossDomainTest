using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Security;

[Owner(Team.Plan)]
public class SecurityTests : TestBase
{
    [Test]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsAssociatedWithCitizen_ExpectNoErrors()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InJobSearch().AsCitizen().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsStar().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsJobCenter().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCitizen_ExpectNotAuthorizedWithErrorCode4575()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            const int expectedErrorCode = 4575;
            await executor.InJobSearch().AsJobCenter("75100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund("17").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator("00000000", "10100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCallingUser_ExpectPermissionDeniedWithErrorCode1100()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        TestPersonBuilder builder = TestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            const int expectedErrorCode = 1100;
            await executor.InJobSearch().AsStar(StarApplication.EOeS).ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsJobCenter("47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund("95").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator("12345678", "47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    private IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithJobSearch();
    }
}