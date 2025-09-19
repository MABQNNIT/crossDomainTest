using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.Foundation.Framework.ErrorHandling;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Security;

public class SecurityTests : TestBase
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsAssociatedWithCitizen_ExpectNoErrors()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        await executor.InJobSearch().AsCitizen(StarApplication.JobSearch).Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsStar().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsJobCenter().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsUnemploymentFund().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsExternalOperator().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCitizen_ExpectNotAuthorizedWithErrorCode4575()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        const int expectedErrorCode = ExceptionHelper.Code.NOT_AUTHORIZED;
        await executor.InJobSearch().AsJobCenter("75100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsUnemploymentFund("17").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsExternalOperator("00000000", "10100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCallingUser_ExpectPermissionDeniedWithErrorCode4575()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironmentBuilder();

        ICrossDomainTestPersonBuilder builder = CrossDomainTestPersonBuilder.Create()
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder);

        const int expectedErrorCode = ExceptionHelper.Code.NOT_AUTHORIZED;
        await executor.InJobSearch().AsStar().ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsJobCenter("47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsUnemploymentFund("95").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        await executor.InJobSearch().AsExternalOperator("12345678", "47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
    }

    private IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.CreateEmpty()
            .WithJobSearch();
    }
}