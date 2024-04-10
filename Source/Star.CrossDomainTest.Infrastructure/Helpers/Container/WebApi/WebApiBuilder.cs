using DotNet.Testcontainers.Images;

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
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
            //.WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80")
            //.WithEnvironment("Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command", "Debug") //ensure that sql if only logged on debug level
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("FeatureManagement__EnableJwtSecurity", "true")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "true")
            .WithEnvironment("FeatureManagement__EnableMedlemskabstilknytningsService", "true")
            .WithEnvironment("FeatureManagement__EnableJwtTokenValidation", "true")
            .WithEnvironment("FeatureManagement__EnableKestrel", "true")
            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
            .WithExposedPort(443)
            .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()));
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