//using DotNet.Testcontainers.Images;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

//public class WebApiBuilderBase : ContainerBuilder<WebApiBuilderBase, WebApiContainer, WebApiConfiguration>
//{
//    protected WebApiBuilderBase() : this(new WebApiConfiguration())
//    {
//        DockerResourceConfiguration = Init().DockerResourceConfiguration;
//    }

//    private WebApiBuilderBase(WebApiConfiguration resourceConfiguration)
//        : base(resourceConfiguration)
//    {
//        DockerResourceConfiguration = resourceConfiguration;
//    }

//    protected override WebApiConfiguration DockerResourceConfiguration { get; }

//    public override WebApiContainer Build()
//    {
//        Validate();
//        return new WebApiContainer(DockerResourceConfiguration);
//    }

//    protected override WebApiBuilderBase Init()
//    {
//        return base.Init()
//            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "true")
//            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
//            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
//            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
//            .WithDefaultFeatureFlags()
//            .WithLogger(StarLogger.Instance)
//            .WithExposedPort(443)
//            .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
//            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()));
//    }

//    protected override WebApiBuilderBase Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
//    }

//    protected override WebApiBuilderBase Clone(IContainerConfiguration resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new WebApiConfiguration(resourceConfiguration));
//    }

//    protected override WebApiBuilderBase Merge(WebApiConfiguration oldValue, WebApiConfiguration newValue)
//    {
//        return new WebApiBuilderBase(new WebApiConfiguration(oldValue, newValue));
//    }
//}