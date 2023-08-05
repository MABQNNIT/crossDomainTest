using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public record UsernamePassword(string UserName, string Password);

/// <param name="AppCredential">Credentials for running the application</param>
/// <param name="DeployCredentials">Elevated permissions for setting up/migrate the database</param>
/// <param name="BatchjobCredentials">Credentials for executing batchjobs</param>
public record UsernamePasswordSet(UsernamePassword AppCredential, UsernamePassword? DeployCredentials = null, UsernamePassword? BatchjobCredentials = null)
{
    public IEnumerable<string> GetAllUserNames()
    {
        return new[]
        {
            AppCredential.UserName,
            DeployCredentials?.UserName,
            BatchjobCredentials?.UserName
        }.Where(x => x is not null)!; //it is not mandatory to have all usernames set
    }
}

public sealed class MsSqlContainer : DockerContainer
{
    private readonly MsSqlConfiguration _configuration;

    public MsSqlContainer(MsSqlConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string? ContainerName => _configuration.ContainerName;
    public int? ExternalPort => _configuration.ExternalPort;

    
    public async Task<ExecResult> ExecScriptAsync(string scriptContent, UsernamePassword credentials)
    {
        var scriptFilePath = string.Join("/", string.Empty, "tmp", Guid.NewGuid().ToString("D"), Path.GetRandomFileName());

        await CopyFileAsync(scriptFilePath, Encoding.Default.GetBytes(scriptContent), 493).ConfigureAwait(false);

        return await ExecAsync(new[] { "/opt/mssql-tools/bin/sqlcmd", "-b", "-r", "1", "-U", credentials.UserName, "-P", credentials.Password, "-i", scriptFilePath }, CancellationToken.None).ConfigureAwait(false);
    }
}
