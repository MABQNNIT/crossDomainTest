using Docker.DotNet.Models;
using DotNet.Testcontainers;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public sealed class MsSqlBuilder : ContainerBuilder<MsSqlBuilder, MsSqlContainer, MsSqlConfiguration>
{
    public const string DefaultUsername = "sa";
    public const string DefaultPassword = "Tes!!t1_23";

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlBuilder" /> class.
    /// </summary>
    public MsSqlBuilder()
        : this(new MsSqlConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    private MsSqlBuilder(MsSqlConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    protected override MsSqlConfiguration DockerResourceConfiguration { get; }

    public override MsSqlContainer Build()
    {
        Validate();
        return new MsSqlContainer(DockerResourceConfiguration, TestcontainersSettings.Logger);
    }

    /// <inheritdoc />
    protected override MsSqlBuilder Init()
    {
        return base.Init()
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new WaitUntil()));
    }

    /// <inheritdoc />
    protected override void Validate()
    {
        base.Validate();

        _ = Guard.Argument(DockerResourceConfiguration.Database, nameof(DockerResourceConfiguration.Database))
            .NotNull()
            .NotEmpty();

        _ = Guard.Argument(DockerResourceConfiguration.ContainerName, nameof(DockerResourceConfiguration.ContainerName))
            .NotNull()
            .NotEmpty();
    }

    /// <inheritdoc />
    protected override MsSqlBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override MsSqlBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override MsSqlBuilder Merge(MsSqlConfiguration oldValue, MsSqlConfiguration newValue)
    {
        return new MsSqlBuilder(new MsSqlConfiguration(oldValue, newValue));
    }

    public MsSqlBuilder WithDatabase(string database)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(database: database));
    }

    public MsSqlBuilder WithContainerName(string containerName)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(containerName: containerName));
    }

    public MsSqlBuilder WithExternalPort(int externalPort)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(externalPort: externalPort));
    }

    private sealed class WaitUntil : IWaitUntil
    {
        private readonly string[] _command = { "/opt/mssql-tools/bin/sqlcmd", "-Q", "SELECT 1;", "-U", MsSqlBuilder.DefaultUsername, "-P", MsSqlBuilder.DefaultPassword };

        public async Task<bool> UntilAsync(IContainer container)
        {
            ExecResult execResult = await container.ExecAsync(_command).ConfigureAwait(false);
            return 0L.Equals(execResult.ExitCode);
        }
    }
}

public sealed class MsSqlConfiguration : ContainerConfiguration
{
    public MsSqlConfiguration(string database = null, string containerName = null, int? externalPort = null)
    {
        Database = database;
        ContainerName = containerName;
        ExternalPort = externalPort;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public MsSqlConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public MsSqlConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        // Passes the configuration upwards to the base implementations to create an updated immutable copy.
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public MsSqlConfiguration(MsSqlConfiguration resourceConfiguration)
        : this(new MsSqlConfiguration(), resourceConfiguration)
    {
        // Passes the configuration upwards to the base implementations to create an updated immutable copy.
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MsSqlConfiguration" /> class.
    /// </summary>
    /// <param name="oldValue">The old Docker resource configuration.</param>
    /// <param name="newValue">The new Docker resource configuration.</param>
    public MsSqlConfiguration(MsSqlConfiguration oldValue, MsSqlConfiguration newValue)
        : base(oldValue, newValue)
    {
        Database = BuildConfiguration.Combine(oldValue.Database, newValue.Database);
        ContainerName = BuildConfiguration.Combine(oldValue.ContainerName, newValue.ContainerName);
        ExternalPort = BuildConfiguration.Combine(oldValue.ExternalPort, newValue.ExternalPort);
    }
    public string? Database { get; }
    public string? ContainerName { get; }
    public int? ExternalPort { get; }
}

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