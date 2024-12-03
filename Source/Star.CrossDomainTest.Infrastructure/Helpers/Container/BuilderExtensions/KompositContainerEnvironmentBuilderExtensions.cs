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
                new DatabaseFiles($"starplatform.azurecr.io/komposit-db:{builder.Context.ContainerEnvironment.Komposit.ImageVersion}",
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
                .WithEnvironment("JobSearch__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/jobsearch/")
                .WithEnvironment("VisiteringOgStatus__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/visiteringogstatus/")
                .WithEnvironment("Kontaktforloeb__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/kontaktforloeb/")
                .WithEnvironment("EksternKommunikation__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/eksternkommunikation/")
                .WithEnvironment("Borgerkommunikation__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/borgerkommunikation/")
                .WithEnvironment("EksterneData__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/eksternedata/")
                .WithEnvironment("Virksomhedsindsats__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/virksomhedsindsats/")
                .WithEnvironment("Ydelsesudstilling__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/ydelsesudstilling/")
                .WithEnvironment("Taxonomy__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/taxonomy/")
                .WithEnvironment("Borgerindsats__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/borgerindsats/")
                .WithEnvironment("Match__BaseUrl", "https://" + builder.Context.GetName("apigateway") + "/api/match/")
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
