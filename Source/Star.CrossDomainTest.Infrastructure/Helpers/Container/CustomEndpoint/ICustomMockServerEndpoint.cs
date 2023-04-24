using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public interface ICustomMockServerEndpoint
{
    string ContainerName { get; }
    int Port { get; }
    string Key { get; }
    Uri ToDockerHttpEndpoint();
    Uri ToLocalHttpEndpoint();
}