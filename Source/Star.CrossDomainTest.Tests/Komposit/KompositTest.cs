using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Komposit;

public class KompositTest
{
    private static IContainerEnvironment? _environment = null;

    [Test]
    [JiraIssue("TODO")]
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
    [JiraIssue("TODO")]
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

    private static async Task<IContainerEnvironment> GetEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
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

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_environment is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }
}

