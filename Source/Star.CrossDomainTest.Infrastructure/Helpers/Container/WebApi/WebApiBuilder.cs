using DotNet.Testcontainers.Images;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

public class WebApiBuilderKyndryl : WebApiBuilderBase
{
    private readonly int _port;

    public WebApiBuilderKyndryl(int port)
    {
        _port = port;
    }

    protected override WebApiBuilderBase Init()
    {
        return base.Init()
            .WithPortBinding(_port, 443)
            .WithEnvironment("FeatureManagement__EnableJwtSecurity", "false")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .WithEnvironment("FeatureManagement__EnableMedlemskabstilknytningsService", "false")
            .WithEnvironment("FeatureManagement__EnableJwtTokenValidation", "false")
            .WithEnvironment("FeatureManagement__EnableKestrel", "false");
    }
}

public class WebApiBuilderSit : WebApiBuilderBase
{
    private int _port;

    public WebApiBuilderSit(int port)
    {
        _port = port;
    }

    protected override WebApiBuilderBase Init()
    {
        return base.Init()
            .WithPortBinding(_port, 80)
            .WithEnvironment("FeatureManagement__EnableJwtSecurity", "true")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "true")
            .WithEnvironment("FeatureManagement__EnableMedlemskabstilknytningsService", "true")
            .WithEnvironment("FeatureManagement__EnableJwtTokenValidation", "true")
            .WithEnvironment("FeatureManagement__EnableKestrel", "true");
    }
}

public class WebApiBuilderBase : ContainerBuilder<WebApiBuilderBase, WebApiContainer, WebApiConfiguration>
{
    protected WebApiBuilderBase()
        : this(new WebApiConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    private WebApiBuilderBase(WebApiConfiguration resourceConfiguration)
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

    protected override WebApiBuilderBase Init()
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
            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
            .WithExposedPort(443)
            .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()));
    }

    protected override WebApiBuilderBase Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
    }

    protected override WebApiBuilderBase Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
    }

    protected override WebApiBuilderBase Merge(WebApiConfiguration oldValue, WebApiConfiguration newValue)
    {
        return new WebApiBuilderBase(new WebApiConfiguration(oldValue, newValue));
    }
}