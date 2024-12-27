//using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
//using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
//{
//    public static class JobnetContainerEnvironmentBuilderExtensions
//    {
//        public static IContainerEnvironmentBuilder WithJobnet(this IContainerEnvironmentBuilder builder)
//        {
//            AddBorgerCms(builder);
//            AddJobnetBff(builder);
//            AddJobnetUi(builder);
//            return builder;
//        }

//        private static void AddJobnetUi(IContainerEnvironmentBuilder builder)
//        {
//            var appPort = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("jobnet-ui"));
//            var containerUi = new WebAppBuilder()
//                .DependsOnExpression(() => builder.Context.InitContainer)
//                .DependsOnExpression(() => builder.Context.ContainerEnvironment.JobnetApp.BackendForFrontend)
//                .WithImage($"starplatform.azurecr.io/jobnet-ui:{builder.Context.ContainerEnvironment.JobnetApp.ImageVersion}")
//                .WithName(builder.Context.GetName("jobnet-ui"))
//                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
//                .WithNetwork(builder.Context.Network)
//                //.WithEnvironment("NODE_EXTRA_CA_CERTS", "/etc/ssl/certs/local-ca.crt")
//                .WithEnvironment("PUBLIC_BFF_URL", $"https://star.localhost:{appPort}/bff")
//                .WithEnvironment("BFF_URL",
//                    $"{builder.Context.ContainerEnvironment.JobnetApp.BackendForFrontend!.ToDockerHttpsEndpoint()}")
//                .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
//                //.WithEnvironment("HTTPS_PFX_PASSPHRASE", Constants.LocalPfxPassword)
//                .WithPortBinding(appPort, 3000)
//                .WithResourceMapping(GetJobnetUiSecrets(), "/usr/node/config/secrets.json")
//                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
//                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
//                .Build();

//            builder.Context.Containers.Add(containerUi);
//            builder.Context.ContainerEnvironment.JobnetApp = builder.Context.ContainerEnvironment.JobnetApp with
//            {
//                WebApp = containerUi
//            };
//        }

//        private static void AddJobnetBff(IContainerEnvironmentBuilder builder)
//        {
//            var baseName = "jobnet-bff";

//            var uiAppPort = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("jobnet-ui"));
//            var apiPort = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName(baseName));
//            var containerBff = new WebApiBuilderSit(apiPort)
//                .DependsOnExpression(() => builder.Context.InitContainer)
//                .DependsOnExpression(() => builder.Context.ContainerEnvironment.JobnetApp.Cms!.WebApp)
//                .DependsOnExpression(() => builder.Context.ContainerEnvironment.JobnetApp.Cms!.Database)
//                //.DependsOnExpression(() => ApiGateway)_containerEnvironment.
//                .WithImage($"starplatform.azurecr.io/jobnet-bff:{builder.Context.ContainerEnvironment.JobnetApp.ImageVersion}")
//                .WithName(builder.Context.GetName(baseName))
//                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
//                .WithNetwork(builder.Context.Network)
//                .AddLogConfiguration(baseName)
//                //Latest environment variables are defined here: https://dev.azure.com/STARPLATFORM/STAR/_git/jobnet?path=/development/docker/docker-compose.env.yml
//                .WithEnvironment("UI_URL_BROWSER", $"{builder.Context.GetName("jobnet-ui")}")
//                .WithEnvironment("UI_URL_SERVER", $"https://{builder.Context.GetName("jobnet-ui")}:{uiAppPort}")
//                .WithEnvironment("CMS__URL", $"{builder.Context.ContainerEnvironment.JobnetApp.Cms.WebApp.ToDockerExternalHttpsEndpoint()}")
//                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
//                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
//                .Build();

//            builder.Context.Containers.Add(containerBff);
//            builder.Context.ContainerEnvironment.JobnetApp = builder.Context.ContainerEnvironment.JobnetApp with
//            {
//                BackendForFrontend = containerBff
//            };
//        }

//        private static void AddBorgerCms(IContainerEnvironmentBuilder builder)
//        {
//            var conStr =
//                builder.Context.ContainerEnvironment.DatabaseServer.GetConnectionString("umbracoDb", ContainerEnvironmentBuilder.IsLocalHost,
//                    MsSqlBuilder.SaCredentials);

//            var cmsPort = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("borger-cms"));
//            var containerCms = new WebAppBuilder()
//                .DependsOnExpression(() => builder.Context.InitContainer)
//                .WithImage(
//                    $"starplatform.azurecr.io/borger-cms:{builder.Context.ContainerEnvironment.JobnetApp.ImageVersion}") //let's use the same image tag as jobnet even though borger-cms and jobnet are not in the same repository
//                .WithName(builder.Context.GetName("borger-cms"))
//                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
//                .WithNetwork(builder.Context.Network)
//                .AddLogConfiguration("borger-cms")
//                .WithEnvironment("USE_SSL", "true")
//                .WithEnvironment("ConnectionStrings__umbracoDbDSN", conStr)
//                .WithEnvironment("ConnectionStrings__umbracoDbDSN_ProviderName", "Microsoft.Data.SqlClient")
//                .WithPortBinding(cmsPort, 443)
//                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
//                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
//                .Build();

//            builder.Context.Containers.Add(containerCms);
//            builder.Context.ContainerEnvironment.JobnetApp = builder.Context.ContainerEnvironment.JobnetApp with
//            {
//                Cms = new CmsEnvironment(containerCms,
//                    builder.Context.Containers.OfType<MsSqlContainer>()
//                        .Single()) //this odd construction is caused by Umbraco which has a different setup than other STAR components
//            };
//        }

//    }
//}
