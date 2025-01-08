using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Configuration;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class EksternKommunikationContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithEksternKommunikation(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.EksternKommunikation);
            builder.WithFullIam();
            WithEksternKommunikationDb(builder);
            WithEksternKommunikationWebApi(builder);
            builder.WithEventReceiver(StarApplication.EksternKommunikation, WithEksternKommunikationEventReceiver);
            WithEksternkommunikationFromFoundationEventReceiver(builder);
            WithEksternkommunikationQueuedMessageDispatchService(builder);

            return builder;
        }

        private static void WithEksternKommunikationDb(IContainerEnvironmentBuilder builder)
        {
            //UsernamePasswordSet credentialSet = new(
            //    AppCredential: new("Eksternkommunikation_User", "Eksternkommunikation_User123@"),
            //    DeployCredentials: new("Eksternkommunikation_Deploy", "Eksternkommunikation_Deploy123@"),
            //    BatchjobCredentials: null);
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
            const string databaseName = "Eksternkommunikation";

            builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/eksternkommunikation-db:{builder.Context.ContainerEnvironment.EksternKommunikation.ImageVersion}",
                    databaseName, "Eksternkommunikation.mdf", "Eksternkommunikation_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }

        private static void WithEksternKommunikationWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("eksternkommunikation-webapi"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .WithImage(
                    $"starplatform.azurecr.io/eksternkommunikation-webapi:{builder.Context.ContainerEnvironment.EksternKommunikation.ImageVersion}")
                .WithName(builder.Context.GetName("eksternkommunikation-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("eksternkommunikation")
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.EksternKommunikation.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "EksternKommunikationMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", ContainerEnvironmentBuilderContext.SecretEksternKommunikation)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();
            builder.Context.Containers.Add(container);

            builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
            {
                WebApi = container
            };
        }

        private static void WithEksternkommunikationQueuedMessageDispatchService(IContainerEnvironmentBuilder builder)
        {
            var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);
            var container = new ContainerBuilder()
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EksternKommunikation.Database)
                .WithImage(
                    $"starplatform.azurecr.io/eksternkommunikation-queued-message-dispatch-service:{builder.Context.ContainerEnvironment.EksternKommunikation.ImageVersion}")
                .WithName(builder.Context.GetName("eksternkommunikation-queued-message-dispatch-service"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
                .WithEnvironment("ClientCertPassword", cert.PasswordClearText)
                .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
                .WithEnvironment("AppSettings__CallerIdentifier", "CVR:55568510-FID:9200000000964")
                .WithEnvironment("AppSettings__EnvironmentName", "CROSSDOMAINTEST")
                .WithEnvironment("AppSettings__MinimumDurationBetweenBackgroundTaskRunsInSeconds", "10")
                .WithEnvironment("AppSettings__MinimumDurationBetweenMessageDistributionRetriesInSeconds", "10")
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.EksternKommunikation.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
                .Build();
            builder.Context.Containers.Add(container);

            builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
            {
                QueuedMessageDispatchService = container
            };
        }


        private static IContainerEnvironmentBuilder WithEksternKommunikationEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
                {
                    BorgerkommunikationEventReceiver = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
                {
                    VisiteringOgStatusEventReceiver = cont
                }
            },
            {
                StarApplication.DFDG,
                cont => builder.Context.ContainerEnvironment.EksternKommunikation = builder.Context.ContainerEnvironment.EksternKommunikation with
                {
                    DfdgEventReceiver = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/eksternkommunikation-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.EksternKommunikation.ImageVersion}",
                    "eksternkommunikation",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.EksternKommunikation.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }

        private static void WithEksternkommunikationFromFoundationEventReceiver(IContainerEnvironmentBuilder builder)
        {
            var environmentVariables = new Dictionary<string, string>
            {
                { "FeatureManagement__UseInboxPatternWhenSendingWsm", "false" }
            };

            var arg = new EventReceiverArgs(
                "foundation",
                $"starplatform.azurecr.io/eksternkommunikation-foundation-eventreceiver:{builder.Context.ContainerEnvironment.EksternKommunikation.ImageVersion}",
                "eksternkommunikation",
                "ConnectionStrings__UserConnectionString",
                builder.Context.ContainerEnvironment.EksternKommunikation.Database,
                cont => builder.Context.ContainerEnvironment.EksternKommunikation =
                    builder.Context.ContainerEnvironment.EksternKommunikation with { Foundation = cont },
                environmentVariables
            );
            builder.WithEventReceiver([arg]);
        }
    }
}
