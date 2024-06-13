namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal sealed class MicrosoftHostingLifeTimeWaitStrategy : IWaitUntil
{
    public async Task<bool> UntilAsync(IContainer container)
    {
        const int maxNumberOfTries = 3;
        int counter = 0;
        while (true)
        {
            try
            {
                var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);
                return stdout.Contains("Application started. Press Ctrl+C to shut down.");
            }
            catch (TimeoutException)
            {
                counter++;
                if (counter > maxNumberOfTries)
                {
                    throw;
                }
                await Task.Delay(100);
            }
        }
    }
}