using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class VisiteringOgStatusContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithVisiteringOgStatus(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.VisiteringOgStatus);
            builder.WithFullIam();
            WithVisiteringOgStatusDb(builder);
            WithVisiteringOgStatusWebApi(builder);

            builder.WithEventReceiver(StarApplication.VisiteringOgStatus, WithVisiteringOgStatusEventReceiver);

            return builder;
        }

        private static void WithVisiteringOgStatusDb(IContainerEnvironmentBuilder builder)
        {
            //UsernamePasswordSet credentialSet = new(
            //    AppCredential: new("VisiteringOgStatus_user", "VisiteringOgStatus_user123@"),
            //    DeployCredentials: new("VisiteringOgStatusn_Deploy", "VisiteringOgStatus_Deploy123@"),
            //    BatchjobCredentials: null);
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "VisiteringOgStatus";
            builder.Context.ContainerEnvironment.VisiteringOgStatus = builder.Context.ContainerEnvironment.VisiteringOgStatus with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    //$"visiteringogstatus-db:latest",
                    $"starplatform.azurecr.io/visiteringogstatus-db:{builder.Context.ContainerEnvironment.VisiteringOgStatus.ImageVersion}",
                    databaseName, "VisiteringOgStatus.mdf", "VisiteringOgStatus_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }

        private static void WithVisiteringOgStatusWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("visiteringogstatus-webapi"));

            var container = new WebApiBuilderSit(port)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .WithImage(
                    $"starplatform.azurecr.io/visiteringogstatus-webapi:{builder.Context.ContainerEnvironment.VisiteringOgStatus.ImageVersion}")
                .WithName(builder.Context.GetName("visiteringogstatus-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("visiteringogstatus")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.VisiteringOgStatus.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("ConnectionStrings__ProfileData",
                    builder.Context.ContainerEnvironment.ProfileDataDb!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "VisiteringOgStatusMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", ContainerEnvironmentBuilderContext.SecretVisiteringOgStatus)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.VisiteringOgStatus = builder.Context.ContainerEnvironment.VisiteringOgStatus with
            {
                WebApi = container
            };
        }

        private static IContainerEnvironmentBuilder WithVisiteringOgStatusEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.VisiteringOgStatus = builder.Context.ContainerEnvironment.VisiteringOgStatus with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.DFDG,
                cont => builder.Context.ContainerEnvironment.VisiteringOgStatus = builder.Context.ContainerEnvironment.VisiteringOgStatus with
                {
                    EventReceiverDFDG = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/visiteringogstatus-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.VisiteringOgStatus.ImageVersion}",
                    //ImageName: $"visiteringogstatus-borgerkomm-eventreceiver:latest",
                    "visiteringogstatus",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.VisiteringOgStatus.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }

    }
}
