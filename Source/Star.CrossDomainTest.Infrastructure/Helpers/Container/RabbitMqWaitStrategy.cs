using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

//copy from https://github.com/testcontainers/testcontainers-dotnet/blob/develop/src/Testcontainers.MsSql/MsSqlBuilder.cs
internal sealed class RabbitMqWaitStrategy : IWaitUntil
{
    /// <inheritdoc />
    public async Task<bool> UntilAsync(IContainer container)
    {
        var (stdout, _) = await container.GetLogsAsync(timestampsEnabled: false)
            .ConfigureAwait(false);

        return stdout.Contains("Server startup complete");
    }
}