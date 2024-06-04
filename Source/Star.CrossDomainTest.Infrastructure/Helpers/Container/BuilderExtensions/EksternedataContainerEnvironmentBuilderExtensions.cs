using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.EksterneData.CrossDomainTest;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class EksternedataContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithEksterneData(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.EksterneData);
            builder.WithFullIam();
            WithEksterneDataDb(builder);
            WithStagingDwhDb(builder);
            WithEksterneDataWebApi(builder);
            WithEksterneDataEventPublisher(builder);

            return builder;
        }

        private static void WithEksterneDataDb(IContainerEnvironmentBuilder builder, bool seedDatabase = true)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "EksterneData";
            builder.Context.ContainerEnvironment.EksterneData = builder.Context.ContainerEnvironment.EksterneData with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/eksternedata-db:{builder.Context.ContainerEnvironment.EksterneData.ImageVersion}",
                    databaseName, "EksterneData.mdf", "EksterneData_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);

            if (seedDatabase)
            {
                builder.Context.DatabaseSeeds.Add(new DatabaseSeed(builder.Context.ContainerEnvironment.EksterneData.Database,
                    (x, s) => new EksterneDataStaticTestDataCreatorFactory().Create(x).Create(s)));
            }
        }

        private static void WithEksterneDataWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("eksternedata-webapi"));

            var container = new WebApiBuilderSit(port)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithImage($"starplatform.azurecr.io/eksternedata-webapi:{builder.Context.ContainerEnvironment.EksterneData.ImageVersion}")
                .WithName(builder.Context.GetName("eksternedata-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.EksterneData.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("IdentityServer__Audience", "eksternedata")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.EksterneData = builder.Context.ContainerEnvironment.EksterneData with
            {
                WebApi = container
            };
        }

        private static void WithEksterneDataEventPublisher(IContainerEnvironmentBuilder builder)
        {
            BuildBatchJobContainerDelegate func = (batchJobName, correlationId) =>
                new ContainerBuilder()
                    .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                    .DependsOnExpression(() => builder.Context.ContainerEnvironment.EksterneData.StagingDatabase)
                    .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                    .WithImage($"starplatform.azurecr.io/eksternedata-eventpublisher:{builder.Context.ContainerEnvironment.EksterneData.ImageVersion}")
                    .WithName(builder.Context.GetName($"eksternedata-batchjobs-{batchJobName.ToLower()}"))
                    .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                    .AddLogConfiguration("eksternedata-eventpublisher")
                    .AddBatchjobFeatures()
                    .WithNetwork(builder.Context.Network)
                    .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                    .WithEnvironment("BiStaging",
                        builder.Context.ContainerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                    .WithEnvironment("ConnectionStrings__BiStaging",
                        builder.Context.ContainerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                    .WithEnvironment("CorrelationId", correlationId.ToString())
                    .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll")
                    .WithCommand("--name=BorgerstamdataOpdateretEventV2")
                    .Build();

            builder.Context.ContainerEnvironment.EksterneData = builder.Context.ContainerEnvironment.EksterneData with
            {
                EventPublisherBatchJob = func
            };
        }

        private static void WithStagingDwhDb(IContainerEnvironmentBuilder builder)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
            const string databaseName = "Staging_DWH";
            builder.Context.ContainerEnvironment.EksterneData = builder.Context.ContainerEnvironment.EksterneData with
            {
                StagingDatabase = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };
            var databaseFiles =
                new DatabaseFiles(
                    $"starplatform.azurecr.io/eksternedata-staging_dwh-db:{builder.Context.ContainerEnvironment.EksterneData.ImageVersion}",
                    databaseName, "Staging_DWH.mdf", "Staging_DWH_log.ldf", credentialSet);

            builder.Context.DataFilesList.Add(databaseFiles);
        }

        //public static IContainerEnvironmentBuilder WithYdelsesudstilling(this IContainerEnvironmentBuilder builder)
        //{
        //    builder.Context._applications.Add(StarApplication.Ydelsesudstilling);
        //    builder.WithFullIam();
        //    WithYdelsesudstillingDb(builder);
        //    WithYdelsesudstillingWebApi(builder);
        //    builder.WithEventReceiver(StarApplication.Ydelsesudstilling, (publisher, additionalPublishers) => WithYdelsesudstillingEventReceiver(builder, publisher, additionalPublishers));

        //    return builder;
        //}

        //private static void WithYdelsesudstillingDb(IContainerEnvironmentBuilder builder)
        //{
        //    var context = builder.Context;
        //    UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        //    const string databaseName = "Ydelsesudstilling";
        //    context._containerEnvironment.Ydelsesudstilling = context._containerEnvironment.Ydelsesudstilling with
        //    {
        //        Database = new DatabaseContext(context._containerEnvironment.DatabaseServer, databaseName, credentialSet)
        //    };

        //    var databaseFiles =
        //        new DatabaseFiles(
        //            $"starplatform.azurecr.io/ydelsesudstilling-db:{context._containerEnvironment.Ydelsesudstilling.ImageVersion}",
        //            databaseName, "Ydelsesudstilling.mdf", "Ydelsesudstilling_log.ldf", credentialSet);
        //    context._dataFilesList.Add(databaseFiles);
        //}

        //private static void WithYdelsesudstillingWebApi(IContainerEnvironmentBuilder builder)
        //{
        //    var context = builder.Context;
        //    var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("ydelsesudstilling-webapi"));

        //    var container = new WebApiBuilderSit(port)
        //        .DependsOnExpression(() => context._initContainer)
        //        .WithDependency(builder.WithRabbitMq, context._builtDependencies)
        //        .WithImage(
        //            $"starplatform.azurecr.io/ydelsesudstilling-webapi:{context._containerEnvironment.Ydelsesudstilling.ImageVersion}")
        //        .WithName(builder.Context.GetName("ydelsesudstilling-webapi"))
        //        .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
        //        .WithNetwork(context._network)
        //        .AddLogConfiguration("ydelsesudstilling")
        //        .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
        //        .WithEnvironment("ConnectionStrings__UserConnectionString", context._containerEnvironment.Ydelsesudstilling.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
        //        .WithEnvironment("IdentityServer__Authority", context._containerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
        //        .WithEnvironment("IdentityServer__ValidIssuer", $"{context._containerEnvironment.IdentityServer.GetIssuer()}")
        //        .WithEnvironment("IdentityServer__Audience", "ydelsesudstilling")
        //        .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", context._containerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
        //        .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
        //        .WithVolumeMount(context._sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
        //        .Build();

        //    context._containers.Add(container);
        //    context._containerEnvironment.Ydelsesudstilling = context._containerEnvironment.Ydelsesudstilling with
        //    {
        //        WebApi = container
        //    };
        //}

        //private static IContainerEnvironmentBuilder WithYdelsesudstillingEventReceiver(IContainerEnvironmentBuilder builder, StarApplication publisherApplication, params StarApplication[] publisherApplications)
        //{
        //    var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        //    {
        //        {
        //            StarApplication.VisiteringOgStatus,
        //            cont => builder.Context._containerEnvironment.Ydelsesudstilling = builder.Context._containerEnvironment.Ydelsesudstilling with
        //            {
        //                EventReceiverVisiteringOgStatus = cont
        //            }
        //        },
        //        {
        //            StarApplication.Taxonomy,
        //            cont => builder.Context._containerEnvironment.Ydelsesudstilling = builder.Context._containerEnvironment.Ydelsesudstilling with
        //            {
        //                EventReceiverTaxonomy = cont
        //            }
        //        },
        //        {
        //            StarApplication.Borgerkommunikation,
        //            cont => builder.Context._containerEnvironment.Ydelsesudstilling = builder.Context._containerEnvironment.Ydelsesudstilling with
        //            {
        //                EventReceiverBorgerkomm = cont
        //            }
        //        }
        //    };

        //    var args = ContainerEnvironmentBuilder.Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
        //        new EventReceiverArgs(
        //            x.GetValueForDockerImage(),
        //            $"starplatform.azurecr.io/ydelsesudstilling-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context._containerEnvironment.Ydelsesudstilling.ImageVersion}",
        //            "ydelsesudstilling",
        //            "ConnectionStrings__UserConnectionString",
        //            builder.Context._containerEnvironment.Ydelsesudstilling.Database,
        //            map[x]
        //        ));
        //    return builder.WithEventReceiver(args);
        //}
    }
}
