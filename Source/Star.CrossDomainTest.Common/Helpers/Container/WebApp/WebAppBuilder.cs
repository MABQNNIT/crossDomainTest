//using DotNet.Testcontainers.Images;
//using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApp;

//public sealed class WebAppBuilder : ContainerBuilder<WebAppBuilder, WebAppContainer, WebAppConfiguration>
//{
//    public WebAppBuilder()
//        : this(new WebAppConfiguration())
//    {
//        DockerResourceConfiguration = Init().DockerResourceConfiguration;
//    }

//    private WebAppBuilder(WebAppConfiguration resourceConfiguration)
//        : base(resourceConfiguration)
//    {
//        DockerResourceConfiguration = resourceConfiguration;
//    }

//    protected override WebAppConfiguration DockerResourceConfiguration { get; }

//    public override WebAppContainer Build()
//    {
//        Validate();
//        return new WebAppContainer(DockerResourceConfiguration);
//    }

//    protected override WebAppBuilder Init()
//    {
//        return base.Init()
//            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
//            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
//            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
//            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
//            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
//            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
//            .WithLogger(StarLogger.Instance)
//            .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
//            .WithExposedPort(443)
//            //Consider a wait strategy for react application
//            //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
//            ;
//    }

//    protected override WebAppBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new WebAppConfiguration(resourceConfiguration));
//    }

//    protected override WebAppBuilder Clone(IContainerConfiguration resourceConfiguration)
//    {
//        return Merge(DockerResourceConfiguration, new WebAppConfiguration(resourceConfiguration));
//    }

//    protected override WebAppBuilder Merge(WebAppConfiguration oldValue, WebAppConfiguration newValue)
//    {
//        return new WebAppBuilder(new WebAppConfiguration(oldValue, newValue));
//    }
//}