using System;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public record UsernamePassword(string UserName, string Password);

/// <param name="AppCredential">Credentials for running the application</param>
/// <param name="DeployCredentials">Elevated permissions for setting up/migrate the database</param>
/// <param name="BatchjobCredentials">Credentials for executing batchjobs</param>
public record UsernamePasswordSet(UsernamePassword AppCredential, UsernamePassword? DeployCredentials = null, UsernamePassword? BatchjobCredentials = null);

public sealed class MsSqlContainer : DockerContainer
{
    private readonly MsSqlConfiguration _configuration;

    public MsSqlContainer(MsSqlConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string? DatabaseName => _configuration.Database;
    public UsernamePasswordSet Credentials => _configuration.Credentials!;
    public string? ContainerName => _configuration.ContainerName;
    public int? ExternalPort => _configuration.ExternalPort;

    public string GetConnectionString(bool isLocalhost)
    {
        return GetConnectionString(isLocalhost, x => x.AppCredential);
    }

    public string GetConnectionString(bool isLocalhost, Func<UsernamePasswordSet, UsernamePassword?> selector)
    {
        UsernamePassword? credentials = selector(Credentials);
        if (credentials is null)
            throw new ArgumentNullException("Cannot identify credentials", nameof(credentials));

        string server = isLocalhost ? $".,{ExternalPort}" : $"{ContainerName},1433";
        return $@"Server={server};Database={DatabaseName}; User Id={credentials.UserName}; Password={credentials.Password};Trusted_Connection=False;Pooling=true;TrustServerCertificate=true";
    }
}