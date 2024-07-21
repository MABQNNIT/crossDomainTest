using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class KompositContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithKomposit(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Komposit);
            builder.WithFullIam();
            WithKompositDb(builder);
            WithKompositWebApi(builder);

            return builder;
        }

        private static void WithKompositDb(IContainerEnvironmentBuilder builder)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Komposit";
            builder.Context.ContainerEnvironment.Komposit = builder.Context.ContainerEnvironment.Komposit with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                //new DatabaseFiles($"starplatform.azurecr.io/komposit-db:{builder.Context.ContainerEnvironment.Komposit.ImageVersion}",
                new DatabaseFiles($"starplatform.azurecr.io/komposit-db:2024.3-feature-puppeteer-poc-latest-stable",
                    databaseName, "Komposit.mdf", "Komposit_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }


        private static void WithKompositWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("komposit-webapi"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .WithImage($"starplatform.azurecr.io/komposit-webapi:{builder.Context.ContainerEnvironment.Komposit.ImageVersion}")
                //.WithImage($"starplatform.azurecr.io/komposit-webapi:2024.3-feature-puppeteer-poc-latest-stable")
                //.WithImage($"komposit-webapi:latest")
                .WithName(builder.Context.GetName("komposit-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("komposit")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
                .WithEnvironment("ClientCertPassword", Constants.StarClientCert.Password)
                .WithEnvironment("ConnectionStrings__ProfileData",
                    builder.Context.ContainerEnvironment.ProfileDataDb!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Komposit.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("Services__PersonStatusService__address", builder.Context.ContainerEnvironment.Dfdg!.ToDockerHttpsEndpoint(true) + "/PjakTassWCFtService/20/PersonStatusService.svc")
                .WithEnvironment("Services__CodeListService__address", builder.Context.ContainerEnvironment.Dfdg!.ToDockerHttpsEndpoint(true) + "/PjakTassWCFtService/5/CodeListService.svc")
                .WithEnvironment("JobSearch__BaseUrl", "https://" + builder.Context.GetName("jobsearch-webapi"))
                .WithEnvironment("VisiteringOgStatus__BaseUrl", "https://" + builder.Context.GetName("visiteringogstatus-webapi"))
                .WithEnvironment("Kontaktforloeb__BaseUrl", "https://" + builder.Context.GetName("kontaktforloeb-webapi"))
                .WithEnvironment("EksternKommunikation__BaseUrl", "https://" + builder.Context.GetName("eksternkommunikation-webapi"))
                .WithEnvironment("Borgerkommunikation__BaseUrl", "https://" + builder.Context.GetName("borgerkommunikation-webapi"))
                .WithEnvironment("EksterneData__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/eksternedata/")
                .WithEnvironment("Virksomhedsindsats__BaseUrl", "https://" + builder.Context.GetName("virksomhedsindsats-webapi"))
                .WithEnvironment("Ydelsesudstilling__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/ydelsesudstilling/")

                .WithEnvironment("Taxonomy__BaseUrl", "http://" + builder.Context.GetName("taxonomy-webapi"))

                //.WithEnvironment("PUPPETEER_EXECUTABLE_PATH", "/usr/bin/chromium-browser")

                .WithEnvironment("Borgerindsats__BaseUrl", "https://" + builder.Context.GetName("borgerindsats-webapi"))
                .WithEnvironment("Match__BaseUrl", "https://" + builder.Context.GetName("match-webapi"))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("IdentityServer__Audience", "ydelsesudstilling")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithResourceMapping(GetStarCertificate(), "/https/clientcert.pfx")
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.Komposit = builder.Context.ContainerEnvironment.Komposit with
            {
                WebApi = container
            };
        }
    }
}
