using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class StarLoginContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithStarLogin(this IContainerEnvironmentBuilder builder)
        {
            builder.WithStarLoginUI();
            //WithStarLoginCertificateOidcDb();
            //WithStarLoginCertificateOidc();

            return builder;
        }

        public static IContainerEnvironmentBuilder WithStarLoginUI(this IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("star-login-ui"));
            var idsPort = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("identityserverbackend"));
            var starloginUiContainer = new WebAppBuilder()
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithImage($"starplatform.azurecr.io/starlogin-ui:{builder.Context.ContainerEnvironment.StarLoginUi.ImageVersion}")
                .WithName(builder.Context.GetName("star-login-ui"))
                .WithEnvironment("NODE_ENV", "production")
                .WithEnvironment("PUBLIC_BFF_API_URL", builder.Context.ContainerEnvironment.StarLoginUi.ToDockerExternalHttpsEndpoint(port))
                .WithEnvironment("PUBLIC_IDS_API_URL", builder.Context.ContainerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(idsPort)) //"https://star.localhost:6001")
                .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
                .WithPortBinding(port, 3000)
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .Build();
            builder.Context.Containers.Add(starloginUiContainer);

            builder.Context.ContainerEnvironment.StarLoginUi = builder.Context.ContainerEnvironment.StarLoginUi with { WebApp = starloginUiContainer };
            return builder;
        }
    }
}
