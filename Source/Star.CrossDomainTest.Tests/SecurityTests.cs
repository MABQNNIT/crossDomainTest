namespace Star.CrossDomainTest.Tests;

public class SecurityTests
{
    [Test]
    public async Task CallWebService_AsVariousOrganisationsAssociatedWithCitizen_ExpectNoErrors()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.Create(environment)
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //TODO: Fjern nedenstående linje, når SSL fejlen er rettet
            await Task.Delay(2000);

            await executor.InJobSearch().AsCitizen().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsStar().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsJobCenter().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator().Call(x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    [Test]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCitizen_ExpectNotAuthorizedWithErrorCode4575()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.Create(environment)
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //TODO: Fjern nedenstående linje, når SSL fejlen er rettet
            await Task.Delay(2000);

            const int expectedErrorCode = 4575;
            await executor.InJobSearch().AsJobCenter("75100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund("17").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator("00000000", "10100").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    [Test]
    public async Task CallWebService_AsVariousOrganisationsNotAssociatedWithCallingUser_ExpectPermissionDeniedWithErrorCode1100()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.Create(environment)
            .WithJobCenter()
            .WithUnemploymentFund()
            .WithExternalOperatorRun();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            //TODO: Fjern nedenstående linje, når SSL fejlen er rettet
            await Task.Delay(2000);

            const int expectedErrorCode = 1100;
            await executor.InJobSearch().AsStar(StarApplication.EOeS).ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsJobCenter("47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsUnemploymentFund("95").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
            await executor.InJobSearch().AsExtermalOperator("12345678", "47900").ExpectErrorCode(expectedErrorCode, x => x.PersonJobSearchStatus.V3.GetPersonJobSearchStatus());
        }
    }

    private IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithJobSearchDb().WithJobSearchWebApi()
            .Build();
    }
}