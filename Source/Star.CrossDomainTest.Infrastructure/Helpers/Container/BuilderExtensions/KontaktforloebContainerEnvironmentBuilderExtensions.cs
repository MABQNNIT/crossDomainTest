using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using System.Runtime.ConstrainedExecution;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class KontaktforloebContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithKontaktforloeb(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Kontaktforloeb);
            builder.WithFullIam();
            WithKontaktforloebDb(builder);
            WithKontaktforloebWebApi(builder);
            builder.WithEventReceiver(StarApplication.Kontaktforloeb, WithKontaktforloebEventReceiver);

            return builder;
        }

        private static void WithKontaktforloebDb(IContainerEnvironmentBuilder builder)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Kontaktforloeb";
            builder.Context.ContainerEnvironment.Kontaktforloeb = builder.Context.ContainerEnvironment.Kontaktforloeb with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/kontaktforloeb-db:{builder.Context.ContainerEnvironment.Kontaktforloeb.ImageVersion}",
                    databaseName, "Kontaktforloeb.mdf", "Kontaktforloeb_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }

        private static void WithKontaktforloebWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("kontaktforloeb-webapi"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .DependsOn(builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                .WithImage(
                    $"starplatform.azurecr.io/kontaktforloeb-webapi:{builder.Context.ContainerEnvironment.Kontaktforloeb.ImageVersion}")
                .WithName(builder.Context.GetName("kontaktforloeb-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("kontaktforloeb")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Kontaktforloeb.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "KontaktforloebMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", ContainerEnvironmentBuilderContext.SecretKontaktforloeb)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithEnvironment("DFDGCertInfo__CertificateFileName", "/https/clientcert.pfx")
                .WithEnvironment("DFDGCertInfo__CertificatePassword", Constants.StarClientCert.Password)
                .WithResourceMapping(GetStarCertificate(), "/https/clientcert.pfx")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.Kontaktforloeb = builder.Context.ContainerEnvironment.Kontaktforloeb with
            {
                WebApi = container
            };
        }

        private static IContainerEnvironmentBuilder WithKontaktforloebEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.Kontaktforloeb = builder.Context.ContainerEnvironment.Kontaktforloeb with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.Kontaktforloeb = builder.Context.ContainerEnvironment.Kontaktforloeb with
                {
                    EventReceiverBorgerkomm = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/kontaktforloeb-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.Kontaktforloeb.ImageVersion}",
                    "kontaktforloeb",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Kontaktforloeb.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }
    }
}
