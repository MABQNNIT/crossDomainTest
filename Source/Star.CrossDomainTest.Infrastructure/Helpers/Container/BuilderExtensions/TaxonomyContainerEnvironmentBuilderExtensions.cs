using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.Foundation.Framework.Configuration;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions
{
    public static class TaxonomyContainerEnvironmentBuilderExtensions
    {
        public static IContainerEnvironmentBuilder WithTaxonomy(this IContainerEnvironmentBuilder builder)
        {
            builder.Context.Applications.Add(StarApplication.Taxonomy);
            WithTaxonomyDb(builder);
            WithTaxonomyWebApi(builder);

            return builder;
        }

        private static void WithTaxonomyWebApi(IContainerEnvironmentBuilder builder)
        {
            var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("taxonomy"));

            var container = new WebApiBuilderSit(port)
                .DependsOnExpression(() => builder.Context.InitContainer)
                .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithRedis, builder.Context.BuiltDependencies)
                .WithDependency(builder.WithFullIam, builder.Context.BuiltDependencies)
                .WithImage($"starplatform.azurecr.io/taxonomy-webapi:{builder.Context.ContainerEnvironment.Taxonomy.ImageVersion}")
                .WithName(builder.Context.GetName("taxonomy-webapi"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .WithNetwork(builder.Context.Network)
                .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    builder.Context.ContainerEnvironment.Taxonomy.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithEnvironment("AppSettings__ConceptUriNameSpace", "http://data.star.dk/esco-star/occupation/")
                .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
                .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")
                .WithEnvironment("IdentityServer__Audience", "taxonomy")
                .WithEnvironment("taxonomysecret", ContainerEnvironmentBuilderContext.SecretTaxo)
                .WithEnvironment("ydelsesudstillingdomainsecret", ContainerEnvironmentBuilderContext.SecretYdelsesudstilling)
                .WithEnvironment("eksternedatadomainsecret", ContainerEnvironmentBuilderContext.SecretEksterneData)
                .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableMedlemskabstilknytningsService}", "false")
                .AddLogConfiguration("taxonomy")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .WithCustomization(ContainerEnvironmentName.Taxonomy, builder.Context.Customizations)
                .Build();

            builder.Context.Containers.Add(container);
            builder.Context.ContainerEnvironment.Taxonomy = builder.Context.ContainerEnvironment.Taxonomy with { WebApi = container };
        }

        private static void WithTaxonomyDb(IContainerEnvironmentBuilder builder)
        {
            UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

            const string databaseName = "Taxonomy";
            builder.Context.ContainerEnvironment.Taxonomy = builder.Context.ContainerEnvironment.Taxonomy with
            {
                Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
            };

            var databaseFiles =
                new DatabaseFiles($"starplatform.azurecr.io/taxonomy-db-thin:latest-stable", databaseName, "Taxonomy.mdf", "Taxonomy_log.ldf", credentialSet);  //BUG: This image does not follow the pattern of the other images, so it is hardcoded here
                                                                                                                                                                //new DatabaseFiles($"starplatform.azurecr.io/taxonomy-db-thin:{Variables._containerEnvironment.Taxonomy.ImageVersion}", databaseName, "Taxonomy.mdf", "Taxonomy_log.ldf", credentialSet);
            builder.Context.DataFilesList.Add(databaseFiles);
        }

    }
}
