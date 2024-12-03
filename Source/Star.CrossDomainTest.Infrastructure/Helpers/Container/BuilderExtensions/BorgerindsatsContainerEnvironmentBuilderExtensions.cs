using Star.Borgerindsats.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class BorgerindsatsContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithBorgerindsats(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Borgerindsats);
            builder.WithFullIam();
            WithBorgerindsatsDb(builder);
            WithBorgerindsatsWebApi(builder);
            builder.WithEventReceiver(StarApplication.Borgerindsats, WithBorgerindsatsEventReceiver);

            return builder;
        }

        private static void WithBorgerindsatsDb(IContainerEnvironmentBuilder builder, bool seedDatabase = true)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Borgerindsats";
            builder.Context.ContainerEnvironment.Borgerindsats = builder.Context.ContainerEnvironment.Borgerindsats with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/borgerindsats-db:{builder.Context.ContainerEnvironment.Borgerindsats.ImageVersion}",
                    databaseName, "Borgerindsats.mdf", "Borgerindsats_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);

            if (seedDatabase)
            {
                builder.Context.DatabaseSeeds.Add(new DatabaseSeed(builder.Context.ContainerEnvironment.Borgerindsats.Database,
                    (x, s) => new BorgerindsatsStaticTestDataCreatorFactory().Create(x).Create(s)));
            }
        }


        private static void WithBorgerindsatsWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("borgerindsats-webapi"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .WithImage(
                    $"starplatform.azurecr.io/borgerindsats-webapi:{builder.Context.ContainerEnvironment.Borgerindsats.ImageVersion}")
                .WithName(builder.Context.GetName("borgerindsats-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("borgerindsats")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Borgerindsats.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("ConnectionStrings__ProfileData",
                    builder.Context.ContainerEnvironment.ProfileDataDb!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "JobSearchMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", ContainerEnvironmentBuilderContext.SecretBorgerindsats)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.Borgerindsats = builder.Context.ContainerEnvironment.Borgerindsats with
            {
                WebApi = container
            };
        }

        private static IContainerEnvironmentBuilder WithBorgerindsatsEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.Borgerindsats = builder.Context.ContainerEnvironment.Borgerindsats with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.Kontaktforloeb,
                cont => builder.Context.ContainerEnvironment.Borgerindsats = builder.Context.ContainerEnvironment.Borgerindsats with
                {
                    EventReceiverKontaktforloeb = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.Borgerindsats = builder.Context.ContainerEnvironment.Borgerindsats with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/borgerindsats-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.Borgerindsats.ImageVersion}",
                    "borgerindsats",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Borgerindsats.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }

    }
}
