using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlContainer : DockerContainer
{
    private readonly MsSqlConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlContainer" /> class.
    /// </summary>
    /// <param name="configuration">The container configuration.</param>
    /// <param name="logger">The logger.</param>
    public MsSqlContainer(MsSqlConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string? DatabaseName => _configuration.Database;
    public string? ContainerName => _configuration.ContainerName;
    public int? ExternalPort => _configuration.ExternalPort;

    //public string GetConnectionString()
    //{
    //    var properties = new Dictionary<string, string>
    //    {
    //        { "User Id", MsSqlBuilder.DefaultUsername },
    //        { "Server", Hostname + "," + GetMappedPublicPort(MsSqlBuilder.MsSqlPort) },
    //        { "Database", _configuration.Database },
    //        { "Password", MsSqlBuilder.DefaultPassword },
    //        { "TrustServerCertificate", bool.FalseString }
    //    };
    //    return string.Join(";", properties.Select(property => string.Join("=", property.Key, property.Value)));
    //}

    /// <summary>
    /// Executes the SQL script in the MsSql container.
    /// </summary>
    /// <param name="scriptContent">The content of the SQL script to execute.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Task that completes when the SQL script has been executed.</returns>
    public async Task<ExecResult> ExecScriptAsync(string scriptContent, CancellationToken ct = default)
    {
        var scriptFilePath = string.Join("/", string.Empty, "tmp", Guid.NewGuid().ToString("D"), Path.GetRandomFileName());

        await CopyFileAsync(scriptFilePath, Encoding.Default.GetBytes(scriptContent), 493, 0, 0, ct)
            .ConfigureAwait(false);

        return await ExecAsync(new[] { "/opt/mssql-tools/bin/sqlcmd", "-b", "-r", "1", "-U", MsSqlBuilder.DefaultUsername, "-P", MsSqlBuilder.DefaultPassword, "-i", scriptFilePath }, ct)
            .ConfigureAwait(false);
    }
}