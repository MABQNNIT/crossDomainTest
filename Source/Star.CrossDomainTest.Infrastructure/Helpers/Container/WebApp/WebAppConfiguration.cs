using Docker.DotNet.Models;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

public sealed class WebAppConfiguration : ContainerConfiguration
{
    public WebAppConfiguration()
    {
    }

    public WebAppConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public WebAppConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public WebAppConfiguration(WebAppConfiguration resourceConfiguration)
        : this(new WebAppConfiguration(), resourceConfiguration)
    {
    }

    public WebAppConfiguration(WebAppConfiguration oldValue, WebAppConfiguration newValue)
        : base(oldValue, newValue)
    {
    }
}