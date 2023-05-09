//using System.Threading.Tasks;
//using DotNet.Testcontainers.Configurations;
//using DotNet.Testcontainers.Containers;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

////copy from https://github.com/testcontainers/testcontainers-dotnet/blob/develop/src/Testcontainers.MsSql/MsSqlBuilder.cs
//internal sealed class SqlServerWaitStrategy : IWaitUntil
//{
//    private readonly string[] _command = { "/opt/mssql-tools/bin/sqlcmd", "-Q", "SELECT 1;", "-U", "sa", "-P", "Tes!!t1_23" };

//    /// <inheritdoc />
//    public async Task<bool> UntilAsync(IContainer container)
//    {
//        var execResult = await container.ExecAsync(_command)
//            .ConfigureAwait(false);

//        return 0L.Equals(execResult.ExitCode);
//    }
//}