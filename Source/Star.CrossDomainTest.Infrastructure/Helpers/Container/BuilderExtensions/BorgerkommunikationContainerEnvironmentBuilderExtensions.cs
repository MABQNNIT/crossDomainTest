using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class BorgerkommunikationContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithBorgerkommunikation(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Borgerkommunikation);
            builder.WithFullIam();
            WithBorgerkommunikationDb(builder);
            WithBorgerkommunikationWebApi(builder);
            builder.WithEventReceiver(StarApplication.Borgerkommunikation, WithBorgerkommunikationEventReceiver);

            return builder;
        }

        private static void WithBorgerkommunikationDb(IContainerEnvironmentBuilder builder, bool seedDatabase = true)
        {
            //UsernamePasswordSet credentialSet = new(
            //    AppCredential: new("Borgerkommunikation_User", "Borgerkommunikation_User123@"),
            //    DeployCredentials: new("Borgerkommunikation_Deploy", "Borgerkommunikation_Deploy123@"),
            //    BatchjobCredentials: null);
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Borgerkommunikation";
            builder.Context.ContainerEnvironment.Borgerkommunikation = builder.Context.ContainerEnvironment.Borgerkommunikation with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/borgerkommunikation-db:{builder.Context.ContainerEnvironment.Borgerkommunikation.ImageVersion}",
                    databaseName, "Borgerkommunikation.mdf", "Borgerkommunikation_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);

            if (seedDatabase)
            {
                builder.Context.DatabaseSeeds.Add(new DatabaseSeed(builder.Context.ContainerEnvironment.Borgerkommunikation.Database,
                    (x, s) => new BorgerkommunikationStaticTestDataCreatorFactory().Create(x).Create(s)));
            }
        }

        private static void WithBorgerkommunikationWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("borgerkommunikation"));

            var container = new WebApiBuilderSit(port)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithImage($"starplatform.azurecr.io/borgerkommunikation-webapi:{builder.Context.ContainerEnvironment.Borgerkommunikation.ImageVersion}")
                //.WithImage($"borgerkommunikation-webapi:latest") //til test lokalt
                .WithName(builder.Context.GetName("borgerkommunikation-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("borgerkommunikation")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Borgerkommunikation.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("ConnectionStrings__ProfileData",
                    builder.Context.ContainerEnvironment.ProfileDataDb!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "JobSearchMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", ContainerEnvironmentBuilderContext.SecretBorgerkommunikation)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.Borgerkommunikation = builder.Context.ContainerEnvironment.Borgerkommunikation with
            {
                WebApi = container
            };
        }


        private static IContainerEnvironmentBuilder WithBorgerkommunikationEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.EksterneData,
                cont => builder.Context.ContainerEnvironment.Borgerkommunikation = builder.Context.ContainerEnvironment.Borgerkommunikation with
                {
                    EventReceiverEksterneData = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.Borgerkommunikation = builder.Context.ContainerEnvironment.Borgerkommunikation with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.Borgerindsats,
                cont => builder.Context.ContainerEnvironment.Borgerkommunikation = builder.Context.ContainerEnvironment.Borgerkommunikation with
                {
                    EventReceiverBorgerindsats = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/borgerkommunikation-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.Borgerkommunikation.ImageVersion}",
                    //ImageName: $"borgerkomm-{x.GetValueForDockerImage()}-eventreceiver:latest",
                    "borgerkomm",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Borgerkommunikation.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }

    }
}
