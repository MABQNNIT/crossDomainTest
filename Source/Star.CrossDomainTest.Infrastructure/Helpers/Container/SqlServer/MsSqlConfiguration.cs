using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlConfiguration : ContainerConfiguration
{
    public string? Database { get; }
    public string? UserName { get; }
    public string? Password { get; }
    public string? ContainerName { get; }
    public int? ExternalPort { get; }


    public MsSqlConfiguration(string? database = null, string? containerName = null, int? externalPort = null, string? userName = null, string? password = null)
    {
        Database = database;
        ContainerName = containerName;
        ExternalPort = externalPort;
        UserName = userName;
        Password = password;
    }

    public MsSqlConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public MsSqlConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public MsSqlConfiguration(MsSqlConfiguration resourceConfiguration)
        : this(new MsSqlConfiguration(), resourceConfiguration)
    {
    }

    public MsSqlConfiguration(MsSqlConfiguration oldValue, MsSqlConfiguration newValue)
        : base(oldValue, newValue)
    {
        Database = BuildConfiguration.Combine(oldValue.Database, newValue.Database);
        ContainerName = BuildConfiguration.Combine(oldValue.ContainerName, newValue.ContainerName);
        ExternalPort = BuildConfiguration.Combine(oldValue.ExternalPort, newValue.ExternalPort);
        UserName = BuildConfiguration.Combine(oldValue.UserName, newValue.UserName);
        Password = BuildConfiguration.Combine(oldValue.Password, newValue.Password);
    }
}