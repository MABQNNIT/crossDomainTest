using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlContainer : DockerContainer
{
    private readonly MsSqlConfiguration _configuration;

    public MsSqlContainer(MsSqlConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
        _configuration = configuration;
    }

    public string? DatabaseName => _configuration.Database;
    public string? UserName => _configuration.UserName;
    public string? Password => _configuration.Password;
    public string? ContainerName => _configuration.ContainerName;
    public int? ExternalPort => _configuration.ExternalPort;
}