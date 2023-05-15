using Docker.DotNet.Models;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiConfiguration : ContainerConfiguration
{
    public WebApiConfiguration()
    {
    }

    public WebApiConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public WebApiConfiguration(IContainerConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    public WebApiConfiguration(WebApiConfiguration resourceConfiguration)
        : this(new WebApiConfiguration(), resourceConfiguration)
    {
    }

    public WebApiConfiguration(WebApiConfiguration oldValue, WebApiConfiguration newValue)
        : base(oldValue, newValue)
    {
    }
}