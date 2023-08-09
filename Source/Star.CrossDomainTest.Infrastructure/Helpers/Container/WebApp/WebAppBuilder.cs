using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

public sealed class WebAppBuilder : ContainerBuilder<WebAppBuilder, WebAppContainer, WebAppConfiguration>
{
    public WebAppBuilder()
        : this(new WebAppConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    private WebAppBuilder(WebAppConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    protected override WebAppConfiguration DockerResourceConfiguration { get; }

    public override WebAppContainer Build()
    {
        Validate();
        return new WebAppContainer(DockerResourceConfiguration, TestcontainersSettings.Logger);
    }

    protected override WebAppBuilder Init()
    {
        return base.Init()
            //.WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            //.WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            //.WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            //.WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            //.WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            //.WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            //.WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithExposedPort(443)
            //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy())) //TODO: this ought to be in place, but causes timeout exception when starting LSS in webapp.
            ;
    }

    protected override WebAppBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebAppConfiguration(resourceConfiguration));
    }

    protected override WebAppBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebAppConfiguration(resourceConfiguration));
    }

    protected override WebAppBuilder Merge(WebAppConfiguration oldValue, WebAppConfiguration newValue)
    {
        return new WebAppBuilder(new WebAppConfiguration(oldValue, newValue));
    }
}