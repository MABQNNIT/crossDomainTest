using System.Threading.Tasks;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EventReceiver;

public sealed class EventReceiverContainerBuilder : ContainerBuilder<EventReceiverContainerBuilder, EventReceiverContainer, EventReceiverConfiguration>
{
    public EventReceiverContainerBuilder()
        : this(new EventReceiverConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    private EventReceiverContainerBuilder(EventReceiverConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    protected override EventReceiverConfiguration DockerResourceConfiguration { get; }

    public override EventReceiverContainer Build()
    {
        Validate();
        return new EventReceiverContainer(DockerResourceConfiguration, TestcontainersSettings.Logger);
    }

    protected override EventReceiverContainerBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
    }

    protected override EventReceiverContainerBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(resourceConfiguration));
    }

    protected override EventReceiverContainerBuilder Merge(EventReceiverConfiguration oldValue, EventReceiverConfiguration newValue)
    {
        return new EventReceiverContainerBuilder(new EventReceiverConfiguration(oldValue, newValue));
    }

    public EventReceiverContainerBuilder WithPublisherApplication(StarApplication publisherApplication)
    {
        return Merge(DockerResourceConfiguration, new EventReceiverConfiguration(publisherApplication));
    }

    public sealed class WaitUntil : IWaitUntil
    {
        private readonly string[] _command;

        public WaitUntil(UsernamePassword credentials)
        {
            _command = new[] { "/opt/EventReceiver-tools/bin/sqlcmd", "-Q", "SELECT 1;", "-U", credentials.UserName, "-P", credentials.Password };
        }

        public async Task<bool> UntilAsync(IContainer container)
        {
            ExecResult execResult = await container.ExecAsync(_command).ConfigureAwait(false);
            return 0L.Equals(execResult.ExitCode);
        }
    }
}