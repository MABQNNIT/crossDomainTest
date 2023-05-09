using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Cqs.BatchJob;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public static class BatchJobExtensions
{
    public static async Task<ReturnCode> Execute(this IContainer container)
    {
        await container.StartAsync();
        long exitCode = await container.GetExitCodeAsync();
        var logs = await container.GetLogsAsync();
        await container.StopAsync();
        await container.DisposeAsync();

        var result = new ContainerExecutionResult(exitCode, logs.Stdout);
        ReturnCode returnCode = (ReturnCode)result.ExitCode;

        if (returnCode != ReturnCode.Success)
        {
            throw new BatchJobFailedException(result.Stdout);
        }

        return returnCode;
    }
}