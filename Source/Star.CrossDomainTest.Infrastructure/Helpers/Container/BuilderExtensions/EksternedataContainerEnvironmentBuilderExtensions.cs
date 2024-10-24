using DotNet.Testcontainers.Images;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.EksterneData.CrossDomainTest;
using System.Runtime.ConstrainedExecution;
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
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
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
                    .WithEnvironment("BatchLogServiceGateway__CertificateFileName", "/https/clientcert.pfx")
                    .WithEnvironment("BatchLogServiceGateway__CertificatePassword", Constants.StarClientCert.Password)
                    .WithEnvironment("BiStaging",
                        builder.Context.ContainerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                    .WithEnvironment("ConnectionStrings__BiStaging",
                        builder.Context.ContainerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                    .WithEnvironment("CorrelationId", correlationId.ToString())
                    .WithDefaultFeatureFlags()
                    .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll")
                    .WithEnvironment("BatchLogServiceGateway__CertificateFileName", "/https/clientcert.pfx")
                    .WithEnvironment("BatchLogServiceGateway__CertificatePassword", Constants.StarClientCert.Password)
                    .WithResourceMapping(GetStarCertificate(), "/https/clientcert.pfx")
                    .WithCommand("--name=BorgerstamdataOpdateretEventV2")
                    .WithImagePullPolicy(PullPolicy.Always)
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
    }
}
