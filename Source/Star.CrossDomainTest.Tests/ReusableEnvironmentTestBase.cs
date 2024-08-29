namespace Star.CrossDomainTest.Tests;

public abstract class ReusableEnvironmentTestBase : TestBase
{
    protected IContainerEnvironment? Environment { get; private set; } = null;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Environment = TestExecutor.StartReusableEnvironment(GetEnvironmentBuilder()).GetAwaiter().GetResult();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (Environment is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }

    protected override Task CleanupDockerNetworks()
    {
        // Do not cleanup networks in reusable environment
        return Task.CompletedTask;
    }

    protected abstract IContainerEnvironmentBuilder GetEnvironmentBuilder();
}