using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class TaxonomyAdminContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithTaxonomyAdmin(this IContainerEnvironmentBuilder builder)
        {
            builder.WithTaxonomyAdminBff();
            builder.WithTaxonomyAdminUi();

            return builder;
        }

        public static IContainerEnvironmentBuilder WithTaxonomyAdminUi(this IContainerEnvironmentBuilder builder)
        {
            var appPort = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("taxonomyadmin"));
            var bffPort = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("taxonomyadminbff"));

            var containerUi = new WebAppBuilder()
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.TaxonomyAdmin.BackendForFrontend)
                .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui:{builder.Context.ContainerEnvironment.TaxonomyAdmin.ImageVersion}")
                .WithName(builder.Context.GetName("taxonomyadmin"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .WithEnvironment("NODE_ENV", "production")
                .WithEnvironment("PUBLIC_API_URL",
                    builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/bff")
                .WithEnvironment("PUBLIC_LOGIN_URL",
                    builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) +
                    "/bff/duendebff/login")
                .WithEnvironment("BFF_URL",
                    builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort))
                .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
                .WithEnvironment("WATCHPACK_POLLING", "true")
                .WithPortBinding(appPort, 3000)
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithResourceMapping(GetJobnetUiSecrets(), "/usr/node/config/secrets.json")
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(containerUi);
            builder.Context.ContainerEnvironment.TaxonomyAdmin = builder.Context.ContainerEnvironment.TaxonomyAdmin with { WebApp = containerUi };
            return builder;
        }

        public static IContainerEnvironmentBuilder WithTaxonomyAdminBff(this IContainerEnvironmentBuilder builder)
        {
            var apiPort = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("taxonomyadminbff"));

            var containerBff = new WebApiBuilderSit(apiPort)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.IdentityServer.WebApi)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.Taxonomy.WebApi)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.ApiGateway.WebApi)
                .WithImage(
                    $"starplatform.azurecr.io/taxonomy-admin-ui-bff:{builder.Context.ContainerEnvironment.TaxonomyAdmin.ImageVersion}")
                .WithName(builder.Context.GetName("taxonomyadminbff"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("taxonomyadminbff")
                .WithEnvironment("UI_URL_BROWSER", "https://taxonomy-admin-ui.star.localhost")
                .WithEnvironment("UI_URL_SERVER", "https://taxonomy-admin-ui.star.localhost:3000")
                .WithEnvironment("OpenIdConnectSettings__Authority", $"{builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpsEndpoint()}")
                .WithEnvironment("OpenIdConnectSettings__ValidIssuer", builder.Context.ContainerEnvironment.IdentityServer.GetIssuer())
                .WithEnvironment("OpenIdConnectSettings__ClientId", "TaxonomyAdmin")
                .WithEnvironment("OpenIdConnectSettings__ClientSecret", "SecretFromAzureKeyvault")
                .WithEnvironment("TaxonomyAdminBffOptions__IdentityServerBasePath", "/bff/duendebff")
                .WithEnvironment("TaxonomyAdminBffOptions__SessionLifetime", "60")
                .WithEnvironment("TaxonomyAdminBffOptions__TaxonomyServiceUrl", $"{builder.Context.ContainerEnvironment.ApiGateway.WebApi!.ToDockerHttpsEndpoint()}")
                .WithEnvironment("TaxonomyAdminBffOptions__RedisHosts", $"{builder.Context.GetName("redis")}:6379")
                .WithEnvironment("TaxonomyAdminBffOptions__RedisPassword", "bffpassword")
                .WithEnvironment("TaxonomyAdminBffOptions__RedisUserName", "taxonomyadminbff")
                .WithEnvironment("TaxonomyAdminBffOptions__RedisPrefix", "taxonomyadminbff")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(containerBff);
            builder.Context.ContainerEnvironment.TaxonomyAdmin =
                builder.Context.ContainerEnvironment.TaxonomyAdmin with { BackendForFrontend = containerBff };

            return builder;
        }
    }
}
