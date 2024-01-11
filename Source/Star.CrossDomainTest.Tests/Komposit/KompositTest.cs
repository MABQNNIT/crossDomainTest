namespace Star.CrossDomainTest.Tests.Komposit;

public class KompositTest
{
    private static IContainerEnvironment? _environment = null;

    [Test]
    [Sequential]
    public async Task Komposit_GetAllCodeLists_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, GetEnvironment))
        {
            var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllCodeLists());
            result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
        }
    }

    [Test]
    [Sequential]
    public async Task Komposit_GetAllErrorCodes_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, GetEnvironment))
        {
            var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllErrorCodeList());
            result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
        }
    }

    [Test]
    [Sequential]
    public async Task Komposit_GetFullMyPlan_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, GetFullMyPlanEnvironment))
        {
            var s = await executor.InBorgerindsats().ExecuteDbOperationAsync
            var activity = await executor.InBorgerindsats().AsStar().Call(x => x.Aktivitet.V1.CreateAktivitet());

            // uddannelses plan!
            var integrationContract = await executor.InBorgerindsats().AsStar().Call(x => x.Integrationslov.V1.CreateIntegrationslovsdata());

            var plan = await executor.InBorgerindsats().AsStar().Call(x => x.Plan.V2.CreatePlan());
            var jobSearchDefinition = await executor.InBorgerindsats().AsStar().Call(x => x.KravTilJobsoegning.V1.CreateKravTilJobsoegning());
            var jobCenterInterview = await executor.InKontaktforloeb().AsStar().Call(x => x.AfholdtSamtale.V1.CreateAfholdtSamtale());
            var myPlanVersions = await executor.InBorgerindsats().AsStar().Call(x => x.MinPlan.V1.GetMinPlanVersioner());
            var minPlanPdf = await executor.InKomposit().AsStar().Call(x => x.MinPlan.V1.GetMinPlanMedFuldtIndhold(myPlanVersions.ReturnValue.MinPlanVersioner.First().VersionId));

        }
    }

    private async static Task<IContainerEnvironment> GetEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        return _environment ??= await GetEnvironmentBuilder().StartEnvironment(onAfterDatabaseStartup);
    }

    private static IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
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
            .WithMatch();
    }

    private async static Task<IContainerEnvironment> GetFullMyPlanEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        return _environment ??= await GetFullMyPlanEnvironment().StartEnvironment(onAfterDatabaseStartup);
    }


    private static IContainerEnvironmentBuilder GetFullMyPlanEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithKomposit()
            .WithKontaktforloeb()
            .WithBorgerindsats();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_environment is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }
}

