using DotNet.Testcontainers.Images;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.Framework.Configuration;
using System.Security.Cryptography.X509Certificates;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;

internal static class ContainerEnvironmentBuilderExtensions
{
    internal static IContainerEnvironmentBuilder WithFullIam(this IContainerEnvironmentBuilder builder)
    {
        if (builder.Context.IsIamInitialized)
        {
            return builder;
        }

        WithIdentityServer(builder);
        WithAuthAccess(builder);
        WithMedlemskabstilknytning(builder);
        WithApiGateway(builder);
        builder.Context.IsIamInitialized = true; //IAM might be requested to be setup multiple times, but we only want to do it once

        return builder;
    }

    private static void WithIdentityServer(IContainerEnvironmentBuilder builder)
    {
        WithIdentityServerDb(builder);
        WithIdentityServerDbSeeder(builder);
        WithIdentityServerWebApi(builder);
    }

    private static void WithAuthAccess(IContainerEnvironmentBuilder builder)
    {
        WithAuthAccessDb(builder);
        WithAuthAccessWebApi(builder);
        builder.WithEventReceiver(StarApplication.EksternKommunikation, WithAuthAccessEngineEventReceiver);
    }

    private static void WithMedlemskabstilknytning(IContainerEnvironmentBuilder builder)
    {
        WithMedlemskabstilknytningDb(builder);
        WithMedlemskabstilknytningWebApi(builder);
        builder.WithEventReceiver(StarApplication.Borgerkommunikation, WithMedlemskabstilknytningEventReceiver);
    }

    internal static IContainerEnvironmentBuilder WithProfileData(this IContainerEnvironmentBuilder builder)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials);
        builder.Context.ContainerEnvironment.ProfileDataDb =
            new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, "ProfileData", credentialSet);
        builder.Context.ContainerEnvironment.BrokerServicesDb =
            new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, "BrokerServices", credentialSet);
        var databaseFiles1 =
            new DatabaseFiles($"starplatform.azurecr.io/profiledata-db:{ContainerEnvironment.ImageVersionGithub}",
                "BrokerServices", "BrokerServices.mdf", "BrokerServices_log.ldf", credentialSet);
        var databaseFiles2 =
            new DatabaseFiles($"starplatform.azurecr.io/profiledata-db:{ContainerEnvironment.ImageVersionGithub}",
                "ProfileData", "ProfileData.mdf", "ProfileData_log.ldf", credentialSet);
        builder.Context.DataFilesList.Add(databaseFiles1);
        builder.Context.DataFilesList.Add(databaseFiles2);
        return builder;
    }

    internal static IContainerEnvironmentBuilder WithRedis(this IContainerEnvironmentBuilder builder)
    {
        var redisPort = PortManager.Instance.GetIncrementedRedisPort(builder.Context.GetName("redis"));

        var container = new ContainerBuilder()
            .WithName(builder.Context.GetName("redis"))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .WithNetwork(builder.Context.Network)
            .WithImage("starplatform.azurecr.io/redis:7.2.1")
            .WithPortBinding(redisPort, 6379)
            .WithWaitStrategy(Wait.ForUnixContainer())
            .WithResourceMapping(GetRedisStartupbash(), "/start_redis.sh")
            .WithResourceMapping(GetRedisConfiguration(), "/usr/local/etc/redis/redis.conf")
            .Build();

        builder.Context.Containers.Add(container);
        builder.Context.ContainerEnvironment.Redis = builder.Context.ContainerEnvironment.Redis with { Redis = container };
        return builder;
    }

    private static void WithApiGateway(IContainerEnvironmentBuilder builder)
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("apigateway"));

        // Define URLs
        var authorityUrl = builder.Context.ContainerEnvironment.IdentityServer.ToDockerHttpEndpoint(builder.Context.GetName("identityserverbackend"));
        var taxonomyBackendUrl = builder.Context.ContainerEnvironment.Taxonomy.ToDockerHttpEndpoint(builder.Context.GetName("taxonomy-webapi"));
        var kompositBackendUrl = builder.Context.ContainerEnvironment.Komposit.ToDockerHttpEndpoint(builder.Context.GetName("komposit-webapi"));
        var ydelsesudstillingBackendUrl = builder.Context.ContainerEnvironment.Ydelsesudstilling.ToDockerHttpEndpoint(builder.Context.GetName("ydelsesudstilling-webapi"));
        var eksterneDataBackendUrl = builder.Context.ContainerEnvironment.EksterneData.ToDockerHttpEndpoint(builder.Context.GetName("eksternedata-webapi"));
        var jobSearchBackendUrl = builder.Context.ContainerEnvironment.JobSearch.ToDockerHttpEndpoint(builder.Context.GetName("jobsearch-webapi"));
        var matchBackendUrl = builder.Context.ContainerEnvironment.Match.ToDockerHttpEndpoint(builder.Context.GetName("match-webapi"));
        var kontaktforloebBackendUrl = builder.Context.ContainerEnvironment.Kontaktforloeb.ToDockerHttpEndpoint(builder.Context.GetName("kontaktforloeb-webapi"));
        var virksomhedsindsatsBackendUrl = builder.Context.ContainerEnvironment.VirksomhedsIndsats.ToDockerHttpEndpoint(builder.Context.GetName("virksomhedsindsats-webapi"));
        var eksternKommunikationBackendUrl = builder.Context.ContainerEnvironment.VirksomhedsIndsats.ToDockerHttpEndpoint(builder.Context.GetName("eksternkommunikation-webapi"));
        var borgerindsatsBackendUrl = builder.Context.ContainerEnvironment.VirksomhedsIndsats.ToDockerHttpEndpoint(builder.Context.GetName("borgerindsats-webapi"));
        var borgerkommunikationBackendUrl = builder.Context.ContainerEnvironment.VirksomhedsIndsats.ToDockerHttpEndpoint(builder.Context.GetName("borgerkommunikation-webapi"));
        var visiteringOgStatusBackendUrl = builder.Context.ContainerEnvironment.VirksomhedsIndsats.ToDockerHttpEndpoint(builder.Context.GetName("visiteringogstatus-webapi"));
        var validIssuer = builder.Context.ContainerEnvironment.IdentityServer.GetIssuer();

        // Define the builder and add environment variables
        var container = new WebApiBuilderApiGateWay(port)
            .DependsOnExpression(() => builder.Context.InitContainer)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.IdentityServer.WebApi)
            .WithImage($"starplatform.azurecr.io/apigateway:{builder.Context.ContainerEnvironment.ApiGateway.ImageVersion}")
            .WithName(builder.Context.GetName("apigateway"))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .AddFeatures(true)
            .WithNetwork(builder.Context.Network)
            .AddLogConfiguration("apigateway")
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("IdentityServerSettings__DiscoveryUrl", authorityUrl)
            .WithEnvironment("IdentityServerSettings__Authority", authorityUrl)
            .WithEnvironment("IdentityServerSettings__ValidIssuer", validIssuer)
            .WithEnvironmentIfValueNotNull("YarpProxyAddressesSettings__TaxonomyBackend", taxonomyBackendUrl)
            .WithEnvironment("FeatureManagement__DisableAllRevocationChecks", "true")
            .WithEnvironment("ProviderOptions__CertificateForwardingHeader", "X-Forwarded-Tls-Client-Cert")
            .WithEnvironment("CertificateSettings__CacheSize", "1024")
            .WithEnvironment("CertificateSettings__CacheEntryExpirationInMinutes", "2")
            .WithEnvironment("DomainOptions__Settings__Ydelsesudstilling__Secret", ContainerEnvironmentBuilderContext.SecretYdelsesudstilling)
            .WithEnvironment("DomainOptions__Settings__Ydelsesudstilling__Url", ydelsesudstillingBackendUrl)
            .WithEnvironment("DomainOptions__Settings__EksterneData__Secret", ContainerEnvironmentBuilderContext.SecretEksterneData)
            .WithEnvironment("DomainOptions__Settings__EksterneData__Url", eksterneDataBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Taxonomy__Secret", ContainerEnvironmentBuilderContext.SecretTaxo)
            .WithEnvironment("DomainOptions__Settings__Taxonomy__Url", taxonomyBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Komposit__Secret", ContainerEnvironmentBuilderContext.SecretKomposit)
            .WithEnvironment("DomainOptions__Settings__Komposit__Url", kompositBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Match__Secret", ContainerEnvironmentBuilderContext.SecretMatch)
            .WithEnvironment("DomainOptions__Settings__Match__Url", matchBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Kontaktforloeb__Secret", ContainerEnvironmentBuilderContext.SecretKontaktforloeb)
            .WithEnvironment("DomainOptions__Settings__Kontaktforloeb__Url", kontaktforloebBackendUrl)
            .WithEnvironment("DomainOptions__Settings__EksternKommunikation__Secret", ContainerEnvironmentBuilderContext.SecretEksternKommunikation)
            .WithEnvironment("DomainOptions__Settings__EksternKommunikation__Url", eksternKommunikationBackendUrl)
            .WithEnvironment("DomainOptions__Settings__JobSearch__Secret", ContainerEnvironmentBuilderContext.SecretJobSearch)
            .WithEnvironment("DomainOptions__Settings__JobSearch__Url", jobSearchBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Virksomhedsindsats__Secret", ContainerEnvironmentBuilderContext.SecretVirksomhedsindsats)
            .WithEnvironment("DomainOptions__Settings__Virksomhedsindsats__Url", virksomhedsindsatsBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Borgerindsats__Secret", ContainerEnvironmentBuilderContext.SecretBorgerindsats)
            .WithEnvironment("DomainOptions__Settings__Borgerindsats__Url", borgerindsatsBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Borgerkommunikation__Secret", ContainerEnvironmentBuilderContext.SecretBorgerkommunikation)
            .WithEnvironment("DomainOptions__Settings__Borgerkommunikation__Url", borgerkommunikationBackendUrl)
            .WithEnvironment("DomainOptions__Settings__VisiteringOgStatus__Secret", ContainerEnvironmentBuilderContext.SecretVisiteringOgStatus)
            .WithEnvironment("DomainOptions__Settings__VisiteringOgStatus__Url", visiteringOgStatusBackendUrl)
            .WithEnvironment("taxonomysecret", ContainerEnvironmentBuilderContext.SecretTaxo)
            .WithEnvironment("ydelsesudstillingdomainsecret", ContainerEnvironmentBuilderContext.SecretYdelsesudstilling)
            .WithEnvironment("eksternedatadomainsecret", ContainerEnvironmentBuilderContext.SecretEksterneData)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithCustomization(ContainerEnvironmentName.ApiGateway, builder.Context.Customizations)
            .Build();

        // Update the environment and add the container
        builder.Context.ContainerEnvironment.ApiGateway = builder.Context.ContainerEnvironment.ApiGateway with { WebApi = container };
        builder.Context.Containers.Add(container);
    }


    internal static IContainerEnvironmentBuilder WithRabbitMq(this IContainerEnvironmentBuilder builder)
    {
        var portServer = PortManager.Instance.GetIncrementedRabbitMqServerPort(builder.Context.GetName("rabbitMq-portServer"));
        var portManagementUi = PortManager.Instance.GetIncrementedRabbitMqGuiPort(builder.Context.GetName("rabbitMq-portManagementUi"));

        var container = new ContainerBuilder()
            .WithName(builder.Context.GetName("myrabbitMq"))
            .WithNetwork(builder.Context.Network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(portManagementUi, 15672)
            .WithPortBinding(portServer, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilMessageIsLogged("Server startup complete")
                .AddCustomWaitStrategy(new RabbitUsersCreator(portManagementUi)))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .Build();

        builder.Context.ContainerEnvironment.EventBroker = builder.Context.ContainerEnvironment.EventBroker with { RabbitMq = container };
        builder.Context.Containers.Add(container);
        return builder;
    }

    internal static IContainerEnvironmentBuilder WithEventReceiver(this IContainerEnvironmentBuilder builder, IEnumerable<EventReceiverArgs> args)
    {
        var list = args.ToList();

        foreach (var arg in list)
        {
            BeforeEventReceiverStartValidation(arg);
            var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);
            var container = new EventReceiverContainerBuilder()
                .DependsOnExpression(() => builder.Context.InitContainer)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.DatabaseServer.Container)
                .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
                .WithImage(arg.ImageName)
                .WithName(builder.Context.GetName($"{arg.NameSeedPrefix}-{arg.Name}-eventreceiver"))
                .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
                .AddLogConfiguration(arg.NameSeedPrefix + "-eventreceiver")
                .WithNetwork(builder.Context.Network)
                .AddEventBrokerSubscriberConfiguration(builder.Context.GetName)
                .WithEnvironment(arg.ConnectionStringConfigurationName,
                    arg.DatabaseContext!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
                .WithWaitStrategy(Wait.ForUnixContainer()
                    .AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
                .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
                .WithEnvironment("ClientCertPassword", cert.PasswordClearText)
                .WithEnvironments(arg.AdditionalEnvironmentVariables)
                .WithDefaultFeatureFlags()
                .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
                .Build();
            builder.Context.Containers.Add(container);

            arg.InitializationAction?.Invoke(container);
        }

        return builder;
    }

    private static void BeforeEventReceiverStartValidation(EventReceiverArgs arg)
    {
        if (arg.InitializationAction is null)
        {
            throw new ArgumentException(
                $"Cannot connect EventReceiver from image {arg.ImageName} to publisher application");
        }
    }

    internal static IContainerEnvironmentBuilder WithCustomMockServer<T>(this IContainerEnvironmentBuilder builder, DockerMockedServer<T> component)
        where T : ICustomMockServerEndpoint
    {
        var configPath =
            Path.GetFullPath($"./Mappings/{component.Endpoint.ScriptFolder}/{component.Endpoint.ScriptSubFolder}");
        var mappingFile = Path.Combine(configPath, "mappings.json");

        if (!File.Exists(mappingFile))
        {
            throw new FileNotFoundException(mappingFile);
        }

        var responseFiles = Directory.GetFiles(configPath).Where(x => !x.Equals(mappingFile)).ToArray();
        if (responseFiles.Length == 0)
        {
            throw new FileNotFoundException("Cannot find any response files");
        }

        var keyStore = BuildKeyStore(GetLocalCertificate(), Constants.LocalPfxPassword, "password");

        //https://hub.docker.com/r/wiremock/wiremock
        var container = new ContainerBuilder()
            .WithNetwork(builder.Context.Network)
            .WithImage("wiremock/wiremock:2.32.0-alpine")
            .WithName(component.Name)
            .WithPortBinding(component.ExternalHttpPort, Constants.WireMockDefaultHttpPort)
            .WithExposedPort(component.ExternalHttpPort)
            .WithBindMounts(responseFiles)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(8080))
            .WithBindMount(mappingFile, "/home/wiremock/mappings/mappings.json", AccessMode.ReadWrite)
            .WithExposedPort(8443)
            .WithPortBinding(component.ExternalHttpsPort, Constants.WireMockDefaultHttpsPort)
            .WithCommand("--https-port", Constants.WireMockDefaultHttpsPort.ToString())
            .WithCommand("--verbose")
            .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .WithResourceMapping(keyStore, "/home/wiremock/keystore.jks")
            .WithCommand("--https-keystore", "/home/wiremock/keystore.jks")
            .WithCommand("--keystore-password", "password")
            .Build();
        builder.Context.Containers.Add(container);
        return builder;
    }

    private static byte[] BuildKeyStore(byte[] certificateBytes, string? certificatePassword, string keyStorePassword)
    {
        var certs = new X509Certificate2Collection
        {
            new(certificateBytes, certificatePassword, X509KeyStorageFlags.Exportable)
        };
        return certs.Export(X509ContentType.Pkcs12, keyStorePassword)!;
    }

    internal static void EnsureOnlyOneInstance<TEndpoint>(this IContainerEnvironmentBuilder builder, Func<IContainerEnvironment, DockerMockedServer<TEndpoint>?> selector)
        where TEndpoint : ICustomMockServerEndpoint
    {
        if (selector(builder.Context.ContainerEnvironment) is not null)
        {
            throw new NotSupportedException("Only one instance of this mock can run");
        }
    }

    internal static void WithEventReceiver(this IContainerEnvironmentBuilder builder, StarApplication subscriberApplication, Func<IContainerEnvironmentBuilder, StarApplication[], IContainerEnvironmentBuilder> getEventReceiver)
    {
        builder.Context.EventReceiverActions.Add(x =>
        {
            var applications = x.Where(y => y != subscriberApplication).ToList();
            if (applications.Any())
            {
                getEventReceiver.Invoke(builder, x.ToArray());
            }
        });
    }

    internal static void WithEventReceiver(this IContainerEnvironmentBuilder builder, StarApplication subscriberApplication, Func<StarApplication, StarApplication[], IContainerEnvironmentBuilder> getEventReceiver)
    {
        builder.Context.EventReceiverActions.Add(x =>
        {
            var applications = x.Where(y => y != subscriberApplication).ToList();
            if (applications.Any())
            {
                getEventReceiver.Invoke(x.First(), x.Skip(1).ToArray());
            }
        });
    }

    private static void WithIdentityServerWebApi(IContainerEnvironmentBuilder builder)
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("identityserverbackend"));
        var starLoginPort = PortManager.Instance.GetIncrementedWebAppPort(builder.Context.GetName("star-login-ui"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => builder.Context.InitContainer)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.IdentityServer.Database)
            .WithImage($"starplatform.azurecr.io/identityserver-webapi:{builder.Context.ContainerEnvironment.IdentityServer.ImageVersion}")
            .WithName(builder.Context.GetName("identityserverbackend"))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .WithNetwork(builder.Context.Network)
            .AddLogConfiguration(builder.Context.GetName("identityserverbackend"))
            .WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.IdentityServer.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment("ConnectionStrings__DeployConnectionString", builder.Context.ContainerEnvironment.IdentityServer.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost)).WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.IdentityServer.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment("IssuerUri", builder.Context.ContainerEnvironment.IdentityServer.GetIssuer())
            .WithEnvironment("UserAccessRestService__BaseUrl", builder.Context.ContainerEnvironment.AuthAccessEngine.ToDockerHttpWebServiceUserEndpoint(builder.Context.GetName("authaccessengine")))
            .WithEnvironment("UserAccessRestService__GetAccessScopesPath", "/accessscopes/{subjectSerialNumber}/{organisationCode}/{organisationType}/{domainName}")
            .WithEnvironment("StarLoginBaseUrl", builder.Context.ContainerEnvironment.StarLoginUi.ToDockerExternalHttpsEndpoint(starLoginPort)) // updated variable name to "StarLoginSettings__BaseUrl" in 2024.2
            .WithEnvironment("Idps__testidp__Enable", "true")
            .WithEnvironment("Idps__testidp__Scheme", "testidp")
            .WithEnvironment("Idps__testidp__Name", "OIDC Login")
            .WithEnvironment("Idps__testidp__Authority", "http://testidp.star.localhost")
            .WithEnvironment("Idps__testidp__ValidIssuer", "http://testidp.star.localhost")
            .WithEnvironment("Idps__testidp__ClientId", "IdentityServer")
            .WithEnvironment("Idps__testidp__Secret", "0e159dc2-c774-4888-925f-86e7761e54ac")
            .WithEnvironment("Idps__testidp__Protocol", "http")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithCustomization(ContainerEnvironmentName.IdentityServer, builder.Context.Customizations)
            .Build();

        builder.Context.Containers.Add(container);
        builder.Context.ContainerEnvironment.IdentityServer = builder.Context.ContainerEnvironment.IdentityServer with
        {
            WebApi = container
        };
    }

    private static void WithIdentityServerDb(IContainerEnvironmentBuilder builder)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "IdentityServer";
        builder.Context.ContainerEnvironment.IdentityServer = builder.Context.ContainerEnvironment.IdentityServer with
        {
            Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/identityserver-db-crossdomaintest:{builder.Context.ContainerEnvironment.IdentityServer.ImageVersion}",
                databaseName, "IdentityServer.mdf", "IdentityServer_log.ldf", credentialSet);

        builder.Context.DataFilesList.Add(databaseFiles);
    }

    private static void WithIdentityServerDbSeeder(IContainerEnvironmentBuilder builder)
    {
        var bffPort = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("taxonomyadminbff"));

        var container = new ContainerBuilder()
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.IdentityServer.Database)
            .WithImage($"starplatform.azurecr.io/identityserver-migration-runner:{builder.Context.ContainerEnvironment.IdentityServer.ImageVersion}")
            .WithName(builder.Context.GetName("identityserver-migration-runner"))
            .WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.IdentityServer.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment("ConnectionStrings__DeployConnectionString", builder.Context.ContainerEnvironment.IdentityServer.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment("IdentityStoreOptions__UpdateIdentityServerConfiguration", "true")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__DemoAppWebApiMedlem", "FIG58wIi2zq2VD92")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__JobSearchMedlem", ContainerEnvironmentBuilderContext.SecretJobSearch)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__VirksomhedsindsatsMedlem", ContainerEnvironmentBuilderContext.SecretVirksomhedsindsats)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__MatchMedlem", ContainerEnvironmentBuilderContext.SecretMatch)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__KontaktforloebMedlem", ContainerEnvironmentBuilderContext.SecretKontaktforloeb)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__EksternKommunikationMedlem", ContainerEnvironmentBuilderContext.SecretEksternKommunikation)
			.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__MedlemskabstilknytningClients__VisiteringOgStatusMedlem", ContainerEnvironmentBuilderContext.SecretVisiteringOgStatus)
			.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__taxonomy__ClientName", "API Gateway - Taxonomy")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__taxonomy__ClientSecret", ContainerEnvironmentBuilderContext.SecretTaxo)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__taxonomy__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__ydelsesudstilling__ClientName", "API Gateway - Ydelsesudstilling")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__ydelsesudstilling__ClientSecret", ContainerEnvironmentBuilderContext.SecretYdelsesudstilling)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__ydelsesudstilling__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternedata__ClientName", "API Gateway - Eksterne Data")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternedata__ClientSecret", ContainerEnvironmentBuilderContext.SecretEksterneData)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternedata__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__komposit__ClientName", "API Gateway - KOmposit Data")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__komposit__ClientSecret", ContainerEnvironmentBuilderContext.SecretKomposit)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__komposit__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__jobsearch__ClientName", "API Gateway - JobSearch")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__jobsearch__ClientSecret", ContainerEnvironmentBuilderContext.SecretJobSearch)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__jobsearch__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__virksomhedsindsats__ClientName", "API Gateway - Virksomhedsindsats")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__virksomhedsindsats__ClientSecret", ContainerEnvironmentBuilderContext.SecretVirksomhedsindsats)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__virksomhedsindsats__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__match__ClientName", "API Gateway - Match")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__match__ClientSecret", ContainerEnvironmentBuilderContext.SecretMatch)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__match__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__kontaktforloeb__ClientName", "API Gateway - Kontaktforloeb")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__kontaktforloeb__ClientSecret", ContainerEnvironmentBuilderContext.SecretKontaktforloeb)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__kontaktforloeb__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternkommunikation__ClientName", "API Gateway - EksternKommunikation")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternkommunikation__ClientSecret", ContainerEnvironmentBuilderContext.SecretEksternKommunikation)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__eksternkommunikation__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerindsats__ClientName", "API Gateway - Borgerindsats")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerindsats__ClientSecret", ContainerEnvironmentBuilderContext.SecretBorgerindsats)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerindsats__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerkommunikation__ClientName", "API Gateway - Borgerkommunikation")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerkommunikation__ClientSecret", ContainerEnvironmentBuilderContext.SecretBorgerkommunikation)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__borgerkommunikation__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__visiteringogstatus__ClientName", "API Gateway - VisiteringOgStatus")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__visiteringogstatus__ClientSecret", ContainerEnvironmentBuilderContext.SecretVisiteringOgStatus)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__ApigatewayClients__visiteringogstatus__AccessTokenLifetime", "300")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__ClientName", "Taxonomy Admin")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__ClientSecret", "SecretFromAzureKeyvault")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__EnableImpersonation", "false")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__RedirectUri", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/bff/signin-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__PostLogoutRedirectUri", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/signout-callback-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__BackChannelLogoutUri", builder.Context.ContainerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/duendebff/backchannel")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__AccessTokenLifetime", "900")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__TaxonomyAdmin__SlidingRefreshTokenLifetime", "57600")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__ClientName", "Jobnet for Arbejdsgivere")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__ClientSecret", "FIG58wIi2zq2VD93")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__EnableImpersonation", "false")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__RedirectUri", "https://jobag.star.localhost/auth/signin-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__PostLogoutRedirectUri", "https://jobag.star.localhost/auth/signout-callback-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__BackChannelLogoutUri", "https://jobag.star.localhost/auth/duendebff/backchannel")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__AccessTokenLifetime", "900")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__BffClients__JobAG__SlidingRefreshTokenLifetime", "57600")
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .WithNetwork(builder.Context.Network)
            .WithImagePullPolicy(PullPolicy.Always)
            .Build();

        builder.Context.Containers.Add(container);
    }

    private static void WithMedlemskabstilknytningDb(IContainerEnvironmentBuilder builder)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "MedlemskabstilknytningDb";
        builder.Context.ContainerEnvironment.Medlemskabstilknytning = builder.Context.ContainerEnvironment.Medlemskabstilknytning with
        {
            Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/medlemskabstilknytning-db-thin:{builder.Context.ContainerEnvironment.AuthAccessEngine.ImageVersion}",
                databaseName, "MedlemskabsTilknytningDb.mdf", "MedlemskabsTilknytningDb_log.ldf", credentialSet);

        builder.Context.DataFilesList.Add(databaseFiles);
    }

    private static IContainerEnvironmentBuilder WithMedlemskabstilknytningEventReceiver(this IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => builder.Context.ContainerEnvironment.Medlemskabstilknytning = builder.Context.ContainerEnvironment.Medlemskabstilknytning with
                {
                    BorgerKommunikationEventReceiver = cont
                }
            }
        };

        var args = publisherApplications.Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/medlemskabstilknytning-{x.GetValueForDockerImage()}-eventreceiver:{builder.Context.ContainerEnvironment.Medlemskabstilknytning.ImageVersion}",
                "medlemskabstilknytning",
                "ConnectionStrings__UserConnectionString",
                builder.Context.ContainerEnvironment.Medlemskabstilknytning.Database,
                map[x], new Dictionary<string, string>()
                {
                    {"AppSettings__CallerIdentifier", "NOT_USED"}
                }
            ));
        return builder.WithEventReceiver(args);
    }

    private static void WithMedlemskabstilknytningWebApi(IContainerEnvironmentBuilder builder)
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("medlemskabstilknytning"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => builder.Context.InitContainer)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.Medlemskabstilknytning.Database)
            .WithImage($"starplatform.azurecr.io/medlemskabstilknytning-webapi:{builder.Context.ContainerEnvironment.Medlemskabstilknytning.ImageVersion}")
            .WithName(builder.Context.GetName("medlemskabstilknytning"))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .WithNetwork(builder.Context.Network)
            .WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.Medlemskabstilknytning.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableMedlemskabstilknytningsService}", "false")

            .WithEnvironment("IdentityServer__Authority", builder.Context.ContainerEnvironment.IdentityServer.WebApi!.ToDockerHttpEndpoint())
            .WithEnvironment("IdentityServer__ValidIssuer", $"{builder.Context.ContainerEnvironment.IdentityServer.GetIssuer()}")

            .AddLogConfiguration("medlemskabstilknytning")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        builder.Context.Containers.Add(container);
        builder.Context.ContainerEnvironment.Medlemskabstilknytning = builder.Context.ContainerEnvironment.Medlemskabstilknytning with
        {
            WebApi = container
        };
    }

    private static void WithAuthAccessDb(IContainerEnvironmentBuilder builder)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "AuthAccessEngineDb";
        builder.Context.ContainerEnvironment.AuthAccessEngine = builder.Context.ContainerEnvironment.AuthAccessEngine with
        {
            Database = new DatabaseContext(builder.Context.ContainerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/authaccess-db-thin:{builder.Context.ContainerEnvironment.AuthAccessEngine.ImageVersion}",
                databaseName, "AuthAccessEngineDb.mdf", "AuthAccessEngineDb_log.ldf", credentialSet);

        builder.Context.DataFilesList.Add(databaseFiles);
    }

    private static IContainerEnvironmentBuilder WithAuthAccessEngineEventReceiver(IContainerEnvironmentBuilder builder, params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.EksternKommunikation,
                cont => builder.Context.ContainerEnvironment.AuthAccessEngine = builder.Context.ContainerEnvironment.AuthAccessEngine with
                {
                    EksternKommEventReceiver = cont
                }
            }
        };

        var args = publisherApplications.Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/authaccessengine-eksternkomm-eventreceiver:{builder.Context.ContainerEnvironment.AuthAccessEngine.ImageVersion}",
                "authaccessengine",
                "ConnectionStrings__UserConnectionString",
                builder.Context.ContainerEnvironment.AuthAccessEngine.Database,
                map[x], new Dictionary<string, string>()
                {
                    {"AppSettings__CallerIdentifier", "NOT_USED"}
                }
            ));
        return builder.WithEventReceiver(args);
    }


    private static void WithAuthAccessWebApi(IContainerEnvironmentBuilder builder)
    {
        var authorityUrl =
            builder.Context.ContainerEnvironment.IdentityServer.ToDockerHttpEndpoint(
                builder.Context.GetName("identityserverbackend"));
        var port = PortManager.Instance.GetIncrementedWebApiPort(builder.Context.GetName("authaccessengine"));

        var container = new WebApiBuilderSit(port)
            .WithDependency(builder.WithRabbitMq, builder.Context.BuiltDependencies)
            .DependsOnExpression(() => builder.Context.InitContainer)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.IdentityServer.WebApi)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.AuthAccessEngine.Database)
            .DependsOnExpression(() => builder.Context.ContainerEnvironment.EventBroker.RabbitMq)
            .WithImage($"starplatform.azurecr.io/authaccessengine-webapi:{builder.Context.ContainerEnvironment.AuthAccessEngine.ImageVersion}")
            .WithName(builder.Context.GetName("authaccessengine"))
            .WithCleanUp(ContainerEnvironmentBuilder.DoCleanUp)
            .WithNetwork(builder.Context.Network)
            .AddEventBrokerPublisherConfiguration(builder.Context.GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString", builder.Context.ContainerEnvironment.AuthAccessEngine.Database!.GetConnectionString(ContainerEnvironmentBuilder.IsLocalHost))
            .WithEnvironment($"FeatureManagement__{FeatureFlags.EnableMedlemskabstilknytningsService}", "false") //overwrite this value in AuthAccessEngine
            .WithEnvironment("IdentityServer__Audience", "authaccessengine")
            .WithEnvironment("IdentityServer__Authority", authorityUrl)
            .WithEnvironment("IdentityServer__ValidIssuer", authorityUrl)
            .WithEnvironment("RedisOptions__RedisHosts", $"{builder.Context.GetName("redis")}:6379")
            .WithEnvironment("RedisOptions__RedisPassword", "authaccessenginepassword")
            .WithEnvironment("RedisOptions__RedisUserName", "authaccessengine")
            .WithEnvironment("RedisOptions__RedisPrefix", "authaccessengine")
            .AddLogConfiguration("authaccess")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(builder.Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithCustomization(ContainerEnvironmentName.AuthAccess, builder.Context.Customizations)
            .Build();

        builder.Context.Containers.Add(container);
        builder.Context.ContainerEnvironment.AuthAccessEngine = builder.Context.ContainerEnvironment.AuthAccessEngine with
        {
            WebApi = container
        };
    }
}
