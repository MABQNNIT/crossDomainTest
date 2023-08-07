using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public sealed class WebApiBuilder : ContainerBuilder<WebApiBuilder, WebApiContainer, WebApiConfiguration>
{
    public WebApiBuilder()
        : this(new WebApiConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    private WebApiBuilder(WebApiConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    protected override WebApiConfiguration DockerResourceConfiguration { get; }

    public override WebApiContainer Build()
    {
        Validate();
        return new WebApiContainer(DockerResourceConfiguration, TestcontainersSettings.Logger);
    }

    protected override WebApiBuilder Init()
    {
        return base.Init()
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithExposedPort(443)
            //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy())) //TODO: this ought to be in place, but causes timeout exception when starting LSS in webapp.
            ;
    }

    protected override WebApiBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
    }

    protected override WebApiBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
    }

    protected override WebApiBuilder Merge(WebApiConfiguration oldValue, WebApiConfiguration newValue)
    {
        return new WebApiBuilder(new WebApiConfiguration(oldValue, newValue));
    }
}