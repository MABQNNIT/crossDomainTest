using Docker.DotNet.Models;
using DotNet.Testcontainers;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlBuilder : ContainerBuilder<MsSqlBuilder, MsSqlContainer, MsSqlConfiguration>
{
    public static readonly UsernamePasswordSet DefaultCredentials = new(new ("sa", "Tes!!t1_23"));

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

    protected override void Validate()
    {
        base.Validate();

        _ = Guard.Argument(DockerResourceConfiguration.Database, nameof(DockerResourceConfiguration.Database))
            .NotNull()
            .NotEmpty();

        _ = Guard.Argument(DockerResourceConfiguration.Credentials, nameof(DockerResourceConfiguration.Credentials))
            .NotNull();
    }

    protected override MsSqlBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(resourceConfiguration));
    }

    protected override MsSqlBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(resourceConfiguration));
    }

    protected override MsSqlBuilder Merge(MsSqlConfiguration oldValue, MsSqlConfiguration newValue)
    {
        return new MsSqlBuilder(new MsSqlConfiguration(oldValue, newValue));
    }

    public MsSqlBuilder WithDatabase(string database)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(database: database));
    }
    public MsSqlBuilder WithCredentials(UsernamePasswordSet credentials)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(credentials: credentials));
    }
    public MsSqlBuilder WithContainerName(string containerName)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(containerName: containerName));
    }

    public MsSqlBuilder WithExternalPort(int externalPort)
    {
        return Merge(DockerResourceConfiguration, new MsSqlConfiguration(externalPort: externalPort));
    }

    public sealed class WaitUntil : IWaitUntil
    {
        private readonly string[] _command;

        public WaitUntil(UsernamePassword credentials)
        {
            _command = new[] { "/opt/mssql-tools/bin/sqlcmd", "-Q", "SELECT 1;", "-U", credentials.UserName, "-P", credentials.Password };
        }

        public async Task<bool> UntilAsync(IContainer container)
        {
            ExecResult execResult = await container.ExecAsync(_command).ConfigureAwait(false);
            return 0L.Equals(execResult.ExitCode);
        }
    }
}