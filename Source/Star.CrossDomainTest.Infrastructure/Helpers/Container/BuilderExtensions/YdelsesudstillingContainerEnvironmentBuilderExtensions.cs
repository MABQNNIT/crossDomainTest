using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class YdelsesudstillingContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithYdelsesudstilling(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Ydelsesudstilling);
            builder.WithFullIam();
            WithYdelsesudstillingDb(builder);
            WithYdelsesudstillingWebApi(builder);
            builder.WithEventReceiver(StarApplication.Ydelsesudstilling, (publisher, additionalPublishers) => WithYdelsesudstillingEventReceiver(builder, publisher, additionalPublishers));

            return builder;
        }

        private static void WithYdelsesudstillingDb(IContainerEnvironmentBuilder builder)
        {
            var context = builder.Context;
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Ydelsesudstilling";
            context.ContainerEnvironment.Ydelsesudstilling = context.ContainerEnvironment.Ydelsesudstilling with
            {
                Database = new DatabaseContext(context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/ydelsesudstilling-db:{context.ContainerEnvironment.Ydelsesudstilling.ImageVersion}",
                    databaseName, "Ydelsesudstilling.mdf", "Ydelsesudstilling_log.ldf", credentialSet);
            context.DataFilesList.Add(databaseFiles);
        }

        private static void WithYdelsesudstillingWebApi(IContainerEnvironmentBuilder builder)
        {
            var context = builder.Context;
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("ydelsesudstilling-webapi"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => context.InitContainer)
                .WithDependency(builder.WithRabbitMq, context.BuiltDependencies)
                .WithImage(
                    $"starplatform.azurecr.io/ydelsesudstilling-webapi:{context.ContainerEnvironment.Ydelsesudstilling.ImageVersion}")
                .WithName(builder.Context.GetName("ydelsesudstilling-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(context.Network)
                .AddLogConfiguration("ydelsesudstilling")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString", context.ContainerEnvironment.Ydelsesudstilling.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("IdentityServer__Audience", "ydelsesudstilling")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            context.Containers.Add(container);
            context.ContainerEnvironment.Ydelsesudstilling = context.ContainerEnvironment.Ydelsesudstilling with
            {
                WebApi = container
            };
        }

        private static IContainerEnvironmentBuilder WithYdelsesudstillingEventReceiver(IContainerEnvironmentBuilder builder, StarApplication publisherApplication, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
            {
                {
                    StarApplication.VisiteringOgStatus,
                    cont => builder.Context.ContainerEnvironment.Ydelsesudstilling = builder.Context.ContainerEnvironment.Ydelsesudstilling with
                    {
                        EventReceiverVisiteringOgStatus = cont
                    }
                },
                {
                    StarApplication.Taxonomy,
                    cont => builder.Context.ContainerEnvironment.Ydelsesudstilling = builder.Context.ContainerEnvironment.Ydelsesudstilling with
                    {
                        EventReceiverTaxonomy = cont
                    }
                },
                {
                    StarApplication.Borgerkommunikation,
                    cont => builder.Context.ContainerEnvironment.Ydelsesudstilling = builder.Context.ContainerEnvironment.Ydelsesudstilling with
                    {
                        EventReceiverBorgerkomm = cont
                    }
                }
            };

            var args = ContainerEnvironmentBuilder.Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/ydelsesudstilling-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.Ydelsesudstilling.ImageVersion}",
                    "ydelsesudstilling",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Ydelsesudstilling.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }
    }
}
