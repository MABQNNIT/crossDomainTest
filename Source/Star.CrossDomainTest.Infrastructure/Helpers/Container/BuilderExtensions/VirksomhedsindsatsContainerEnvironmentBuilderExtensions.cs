using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.VirksomhedsIndsats.CrossDomainTest;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class VirksomhedsindsatsContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithVirksomhedsindsats(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Virksomhedsindsats);
            builder.WithFullIam();
            WithVirksomhedsIndsatsDb(builder);
            WithVirksomhedsIndsatsWebApi(builder);
            builder.WithEventReceiver(StarApplication.Virksomhedsindsats, WithVirksomhedsIndsatsEventReceiver);

            return builder;
        }

        private static void WithVirksomhedsIndsatsDb(IContainerEnvironmentBuilder builder, bool seedDatabase = true)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "VirksomhedsIndsats";
            builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/virksomhedsindsats-db:{builder.Context.ContainerEnvironment.VirksomhedsIndsats.ImageVersion}",
                    databaseName, "VirksomhedsIndsats.mdf", "VirksomhedsIndsats_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);

            if (seedDatabase)
            {
                builder.Context.DatabaseSeeds.Add(new DatabaseSeed(builder.Context.ContainerEnvironment.VirksomhedsIndsats.Database,
                    (x, s) => new VirksomhedsIndsatsStaticTestDataCreatorFactory().Create(x).Create(s)));
            }
        }

        private static void WithVirksomhedsIndsatsWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("virksomhedsindsats-webapi"));

            var container = new WebApiBuilderSit(port)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .WithImage(
                    $"starplatform.azurecr.io/virksomhedsindsats-webapi:{builder.Context.ContainerEnvironment.VirksomhedsIndsats.ImageVersion}")
                .WithName(builder.Context.GetName("virksomhedsindsats-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("virksomhedsindsats")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.VirksomhedsIndsats.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("ConnectionStrings__ProfileData",
                    builder.Context.ContainerEnvironment.ProfileDataDb!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "VirksomhedsindsatsMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", "FIG58wIi2zq2VD94")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
            {
                WebApi = container
            };
        }

        private static IContainerEnvironmentBuilder WithVirksomhedsIndsatsEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.EksterneData,
                cont => builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverEksterneData = cont
                }
            },
            {
                StarApplication.Taxonomy,
                cont => builder.Context.ContainerEnvironment.VirksomhedsIndsats = builder.Context.ContainerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverTaxonomy = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/virksomhedsindsats-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.VirksomhedsIndsats.ImageVersion}",
                    "virksomhedsindsats",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.VirksomhedsIndsats.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }
    }
}
