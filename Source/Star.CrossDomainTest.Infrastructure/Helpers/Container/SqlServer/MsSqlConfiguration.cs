using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlConfiguration : ContainerConfiguration
{
    public string? ContainerName { get; }
    public int? ExternalPort { get; }


    public MsSqlConfiguration(string? containerName = null, int? externalPort = null)
    {
        ContainerName = containerName;
        ExternalPort = externalPort;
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
        ContainerName = BuildConfiguration.Combine(oldValue.ContainerName, newValue.ContainerName);
        ExternalPort = BuildConfiguration.Combine(oldValue.ExternalPort, newValue.ExternalPort);
    }
}