using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal sealed class MicrosoftHostingLifeTimeWaitStrategy : IWaitUntil
{
    public async Task<bool> UntilAsync(IContainer container)
    {
        var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false).ConfigureAwait(false);

        return stdout.Contains("Application started. Press Ctrl+C to shut down.");
    }
}