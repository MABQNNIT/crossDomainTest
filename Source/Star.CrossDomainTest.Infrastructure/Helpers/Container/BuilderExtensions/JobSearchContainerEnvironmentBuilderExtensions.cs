using DotNet.Testcontainers.Images;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.Foundation.Framework.CodeListEnums;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class JobSearchContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithJobSearch(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.JobSearch);
            builder.WithFullIam();
            WithJobSearchDb(builder);
            WithJobSearchWebApi(builder);
            builder.WithEventReceiver(StarApplication.JobSearch, WithJobSearchEventReceiver);
            WithJobSearchBatchJobRunner(builder);

            return builder;
        }

        private static void WithJobSearchDb(IContainerEnvironmentBuilder builder)
        {
            //UsernamePasswordSet credentialSet = new(
            //    AppCredential: new("JobSearch_user", "JobSearch_user123@"),
            //    DeployCredentials: new("JobSearch_Deploy", "JobSearch_Deploy123@"),
            //    BatchjobCredentials: new("Jobsearch_Batch", "Jobsearch_Batch123@")); //This user is likely not used in prod
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "JobSearch";
            builder.Context.ContainerEnvironment.JobSearch = builder.Context.ContainerEnvironment.JobSearch with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };
            var databaseFiles =
                new DatabaseFiles($"starplatform.azurecr.io/jobsearch-db:{builder.Context.ContainerEnvironment.JobSearch.ImageVersion}",
                    databaseName, "JobSearch.mdf", "JobSearch_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }

        private static void WithJobSearchWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("jobsearch-webapi"));

            var container = new WebApiBuilderSit(port)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{builder.Context.ContainerEnvironment.JobSearch.ImageVersion}")
                .WithName(builder.Context.GetName("jobsearch-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddLogConfiguration("jobsearch")
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.JobSearch.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint",
                    builder.Context.ContainerEnvironment.Dawa?.Endpoint.GetEndpoint(builder.Context.ContainerEnvironment.Dawa.ToDockerHttpEndpoint()))
                .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress",
                    builder.Context.ContainerEnvironment.AnkiroManagement?.Endpoint.GetEndpoint(builder.Context.ContainerEnvironment.AnkiroManagement
                        .ToDockerHttpEndpoint()))
                .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress",
                    builder.Context.ContainerEnvironment.AnkiroSearch?.Endpoint.GetEndpoint(builder.Context.ContainerEnvironment.AnkiroSearch
                        .ToDockerHttpEndpoint()))
                .WithEnvironment("LetAsylCertInfo__CertificateFileName", "/https/clientcert.pfx")
                .WithEnvironment("LetAsylCertInfo__CertificatePassword", Constants.StarClientCert.Password)
                .WithEnvironment("DFDGCertInfo__CertificateFileName", "/https/clientcert.pfx")
                .WithEnvironment("DFDGCertInfo__CertificatePassword", Constants.StarClientCert.Password)
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("MedlemskabstilknytningsService__BaseUrl", builder.Context.ContainerEnvironment.Medlemskabstilknytning.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ClientId", "JobSearchMedlem")
                .WithEnvironment("IdentityServer__ClientSecret", "FIG58wIi2zq2VD93")
                .WithEnvironment("DFDGCertInfo__CertificateFileName", "/https/clientcert.pfx")
                .WithEnvironment("DFDGCertInfo__CertificatePassword", Constants.StarClientCert.Password)
                .WithEnvironment("Cache__Expiration", "00:00:00")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.JobSearch = builder.Context.ContainerEnvironment.JobSearch with
            {
                WebApi = container
            };
        }


        private static IContainerEnvironmentBuilder WithJobSearchEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
        {
            var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            //StarApplication.EksterneData is temp unused qua DS-13378 { StarApplication.EksterneData, (cont) => JobSearch = JobSearch with { EksterneDataEventReceiver = cont } },
            {
                StarApplication.Borgerindsats,
                cont => builder.Context.ContainerEnvironment.JobSearch =
                    builder.Context.ContainerEnvironment.JobSearch with { BorgerIndsatsEventReceiver = cont }
            },
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.JobSearch = builder.Context.ContainerEnvironment.JobSearch with
                {
                    BorgerKommunikationEventReceiver = cont
                }
            },
            {
                StarApplication.Taxonomy,
                cont => builder.Context.ContainerEnvironment.JobSearch =
                    builder.Context.ContainerEnvironment.JobSearch with { TaxonomyEventReceiver = cont }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => builder.Context.ContainerEnvironment.JobSearch = builder.Context.ContainerEnvironment.JobSearch with
                {
                    VisiteringOgStatusEventReceiver = cont
                }
            }
        };

            var args = publisherApplications.Where(map.ContainsKey).Select(x =>
                new EventReceiverArgs(
                    x.GetValueForDockerImage(),
                    $"starplatform.azurecr.io/jobsearch-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.JobSearch.ImageVersion}",
                    //ImageName: $"jobsearch-{x.GetValueForDockerImage()}-eventreceiver:latest",
                    "jobsearch",
                    "ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.JobSearch.Database,
                    map[x]
                ));
            return builder.WithEventReceiver(args);
        }

        private static void WithJobSearchBatchJobRunner(IContainerEnvironmentBuilder builder)
        {
            var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);

            BuildBatchJobContainerDelegate func = (batchJobName, correlationId) =>
                new ContainerBuilder()
                    .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                    .WithDependency(builder.WithProfileData, builder.Context.BuiltDependencies)
                    .WithImage($"starplatform.azurecr.io/jobsearch-batch-job-runner:{builder.Context.ContainerEnvironment.JobSearch.ImageVersion}")
                    .WithName(builder.Context.GetName($"jobsearch-batch-jobs-{batchJobName.ToLower()}"))
                    .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                    .AddLogConfiguration("jobsearch-batch-job-runner")
                    .AddBatchjobFeatures()
                    .WithNetwork(builder.Context.Network)
                    .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                    .WithEnvironment("ConnectionStrings__UserConnectionString",
                        builder.Context.ContainerEnvironment.JobSearch.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                    .WithEnvironment("CorrelationId", correlationId.ToString())
                    .WithEntrypoint("dotnet", "Star.JobSearch.BatchJobRunner.dll", "--name=" + batchJobName)
                    .WithEnvironment("BatchLogServiceGateway__CertificateFileName", "/https/clientcert.pfx")
                    .WithEnvironment("BatchLogServiceGateway__CertificatePassword", Constants.StarClientCert.Password)
                    .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
                    .WithEnvironment("BatchLogServiceGateway__EndpointAddress",
                        builder.Context.ContainerEnvironment.Dfdg?.ToDockerHttpsEndpoint() + "/BatchLogWCFtService/2/BatchLogService.svc")
                    .WithDefaultFeatureFlags()
                    .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                    .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                    .WithImagePullPolicy(PullPolicy.Always)
                    .Build();

            builder.Context.ContainerEnvironment.JobSearch = builder.Context.ContainerEnvironment.JobSearch with
            {
                BatchJobRunner = func
            };
        }
    }
}
