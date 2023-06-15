using Azure;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder //consider implementing IAsyncDisposable
    : IContainerEnvironmentBuilderStep, IContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public DockerMockedServer<WebHookMockServerEndpoint>? Webhook { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearchEnvironment JobSearch { get; private set; } = new("latest-stable", null, null, null);
    public EksterneDataEnvironment EksterneData { get; private set; } = new("latest-stable", null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; private set; } = new("latest-stable", null, null, null);
    public TaxonomyEnvironment Taxonomy { get; private set; } = new("latest-stable", null, null);
    public IdentityServerEnvironment IdentityServer { get; private set; } = new("RC", null, null);
    public AuthAccessEnvironment AuthAccess { get; private set; } = new("RC", null, null);
    public IContainer? ApiGateway { get; private set; }
    public IContainer? RabbitMqContainer { get; private set; }
    public MsSqlContainer? ProfileDataDbContainer { get; private set; }

    private IContainer? _initContainer;
    private readonly string _randomSeed;
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private readonly List<IContainer> _containers = new();
    public IReadOnlyCollection<IContainer> Containers => _containers;

    private const bool IsLocalHost = false;
    private const bool DoCleanUp = false;

    //below fields are static to ensure that portnumbers are calculated across all parallel running tests (==> no port collision)
    private static int _wireMockPortCounter = 8080;
    private static int _sqlPortCounter = 1434;
    private static int _webApiPortCounter = 5010;
    private static int _rabbitMqGuiPortCounter = 15672;
    private static int _rabbitMqServerPortCounter = 5672;

    internal ContainerEnvironmentBuilder()
    {
        _randomSeed = Guid.NewGuid().ToString("D").Substring(0, 4) + "-";
        _network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(_randomSeed + "cross-domain-test-network")
            .Build();

        _sslTrustStore = new VolumeBuilder()
            .WithName(_randomSeed + "cross-domain-test-ssl-trust-store")
            .Build();
    }

    public IContainerEnvironmentBuilderStep WithProfileData()
    {
        ProfileDataDbContainer = WithDatabase("starplatform.azurecr.io/profiledata-db:2", "ProfileData", GetNameSeed("profiledata-db.star.localhost"));
        return this;
    }

    public ContainerEnvironmentBuilder WithInit()
    {
        _initContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName(GetNameSeed("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        _containers.Add(_initContainer);

        return this;
    }

    #region JobSearch
    public IContainerEnvironmentBuilderStep WithJobSearchDb()
    {
        JobSearch = JobSearch with
        {
            Database = WithDatabase("starplatform.azurecr.io/jobsearch-db:1", "JobSearch", GetNameSeed("jobsearch-db.star.localhost"))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchWebApi()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{JobSearch.ImageVersion}")
            .WithName(GetNameSeed("jobsearch-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDbContainer!))
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(JobSearch.Database)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer)
            .Build();

        _containers.Add(container);
        JobSearch = JobSearch with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:{JobSearch.ImageVersion}")
            .WithName(GetNameSeed("jobsearch-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(JobSearch.Database)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        JobSearch = JobSearch with
        {
            EventReceiver = container
        };

        return this;
    }
    #endregion

    #region EksternKommunikation
    public IContainerEnvironmentBuilderStep WithEksternKommunikationDb()
    {
        EksternKommunikation = EksternKommunikation with
        {
            Database = WithDatabase("starplatform.azurecr.io/eksternkommunikation-db:12", "EksternKommunikation", GetNameSeed("eksternkommunikation-db.star.localhost"))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternKommunikationWebApi()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-webapi:{EksternKommunikation.ImageVersion}")
            .WithName(GetNameSeed("eksternkommunikation-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("UserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDbContainer!))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(RabbitMqContainer)
            .DependsOn(EksternKommunikation.Database)
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternKommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-eventreceiver:{EksternKommunikation.ImageVersion}")
            .WithName(GetNameSeed("eksternkommunikation-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .DependsOn(EksternKommunikation.Database)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation with
        {
            EventReceiver = container
        };

        return this;
    }
    #endregion

    #region EksterneData
    public IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId)
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternedata-eventpublisher:{EksterneData.ImageVersion}")
            .WithName(GetNameSeed($"{batchJob.Name}-eksternedata-eventpublisher.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData.Database!))
            .WithEnvironment("ConnectionStrings__BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData.Database!))
            .WithEnvironment("CorrelationId", correlationId.ToString())
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .DependsOn(EksterneData.Database)
            .DependsOn(RabbitMqContainer)
            .Build();

        EksterneData = EksterneData with
        {
            EventPublisherBatchJob = container
        };

        return container;
    }
    public IContainerEnvironmentBuilderStep WithStagingDwh()
    {
        EksterneData = EksterneData with
        {
            Database = WithDatabase($"starplatform.azurecr.io/staging_dwh-db:{EksterneData.ImageVersion}", "Staging_DWH", GetNameSeed("staging_dwh-db.star.localhost"))
        };
        return this;
    }
    #endregion

    #region Taxonomy
    public IContainerEnvironmentBuilderStep WithTaxonomyDb()
    {
        Taxonomy = Taxonomy with
        {
            Database = WithDatabase("starplatform.azurecr.io/taxonomy-db:1.0.0", "Taxonomy", GetNameSeed("taxonomy-db.star.localhost"))
        };
        return this;
    }
    public IContainerEnvironmentBuilderStep WithTaxonomyWebApi()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/taxonomy:{Taxonomy.ImageVersion}")
            .WithName(GetNameSeed(Taxonomy.BaseName()))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__TaxonomyUserConnectionString", Constants.GetConnectionString(IsLocalHost, Taxonomy.Database!))
            .WithEnvironment("AppSettings__ConceptUriNameSpace", "http://data.star.dk/esco-star/occupation/")
            .WithEnvironment("IdentityServer__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            //.WithEnvironment("IdentityServer__ValidIssuer", "https://identityserverfrontend.star.localhost/auth")
            .WithEnvironment("IdentityServer__Audience", "taxonomy")
            .AddLogConfiguration("taxonomy")
            .WithEnvironment("LOG_FILE_PATH", "starlogs/taxonomy.log")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Taxonomy.Database)
            .DependsOn(RabbitMqContainer)
            .DependsOn(IdentityServer.IDS)
            .Build();

        _containers.Add(container);
        Taxonomy = Taxonomy with
        {
            WebApi = container
        };

        return this;
    }
    #endregion

    #region IdentityServer
    public IContainerEnvironmentBuilderStep WithIDSDb()
    {
        IdentityServer = IdentityServer with
        {
            Database = WithDatabase("starplatform.azurecr.io/mssql/server:2017-CU31-ubuntu-18.04", "IdentityServer", GetNameSeed("identity-server-db.star.localhost"), x => x.WithEnvironment("MSSQL_SA_PASSWORD", MsSqlBuilder.DefaultPassword).WithEnvironment("ACCEPT_EULA", "Y"))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithIDS()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/identityserverbackend:{IdentityServer.ImageVersion}")
            .WithName(GetNameSeed(IdentityServer.BaseName()))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionString", Constants.GetConnectionString(IsLocalHost, IdentityServer.Database!))
            .AddLogConfiguration("identityserverbackend")
            //.WithEnvironment("IdentityServerClientSettings__RedirectUris", "https://taxonomyadmin-t12.star.localhost/bff/signin-oidc") //TODO find ud af hvad dette er for os? Skal det overhovedet med?
            //.WithEnvironment("IdentityServerClientSettings__PostLogoutRedirectUris", "https://taxonomyadmin-t12.star.localhost/bff/signout-callback-oidc") //TODO find ud af hvad dette er for os? Skal det overhovedet med?
            .WithEnvironment("AZURE_CLIENT_ID", "f00980cc-3892-4dd4-9668-93d300d33830")
            .WithEnvironment("AZURE_CLIENT_SECRET", "or58Q~T6tEq7prrdlX8zrpWjjhFrzlyRhwCYzbPC") //Will expire at some point
            .WithEnvironment("AZURE_TENANT_ID", "d27e77b3-7f2d-4911-a163-d08478a39d7")
            .WithEnvironment("AZURE_KEYVAULT_URL", "https://starplatformtest.vault.azure.net/")
            .WithEnvironment("UserAccessRestService__BaseUrl", AuthAccess.ToDockerHttpsWebServiceUserEndpoint(GetNameSeed(AuthAccess.BaseName())))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(IdentityServer.Database)
            .Build();

        _containers.Add(container);
        IdentityServer = IdentityServer with
        {
            IDS = container
        };
        return this;
    }
    #endregion

    #region AuthAccess
    public IContainerEnvironmentBuilderStep WithAuthAccessDb()
    {
        AuthAccess = AuthAccess with
        {
            Database = WithDatabase("starplatform.azurecr.io/authdb:4", "AuthAccessDb", GetNameSeed("authaccessenginedatabase"), x => x.WithEnvironment("MSSQL_SA_PASSWORD", "Your_password123").WithEnvironment("ACCEPT_EULA", "Y")
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new AltWaitUntil("Your_password123", "sa"))))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithAuthAccess()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/authaccessengine:{AuthAccess.ImageVersion}")
            .WithName(GetNameSeed(AuthAccess.BaseName()))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionStrings__DefaultConnection", Constants.GetAuthAccessConnectionString(IsLocalHost, AuthAccess.Database!))
            //.AddLogConfiguration("authaccess")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(AuthAccess.Database)
            .Build();

        _containers.Add(container);
        AuthAccess = AuthAccess with
        {
            AuthAccess = container
        };
        return this;
    }

    #endregion
    public IContainerEnvironmentBuilderStep WithApiGateway()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var apiGateway = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/apigateway:RC")
            .WithName(GetNameSeed("apigateway.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("ApiGateway")
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("IdentityServerSettings__DiscoveryUrl", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__ValidIssuer", IdentityServer.ToDockerHttpsAuthEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("YarpProxyAddressesSettings__TaxonomyBackend", Taxonomy.ToDockerHttpsEndpoint(GetNameSeed(Taxonomy.BaseName())))
            .WithEnvironment("AZURE_CLIENT_ID", "f00980cc-3892-4dd4-9668-93d300d33830")
            .WithEnvironment("AZURE_CLIENT_SECRET", "or58Q~T6tEq7prrdlX8zrpWjjhFrzlyRhwCYzbPC") //Will expire at some point
            .WithEnvironment("AZURE_TENANT_ID", "d27e77b3-7f2d-4911-a163-d08478a39d7")
            .WithEnvironment("AZURE_KEYVAULT_URL", "https://starplatformtest.vault.azure.net/")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(IdentityServer.IDS)
            .DependsOn(Taxonomy.WebApi)
            .Build();

        ApiGateway = apiGateway;

        _containers.Add(apiGateway);
        return this;
    }
    private MsSqlContainer WithDatabase(string imageName, string databaseName, string containerName, Func<MsSqlBuilder, MsSqlBuilder>? func = null)
    {
        int port = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        var builder = new MsSqlBuilder()
            .WithDatabase(databaseName)
            .WithNetwork(_network)
            .WithImage(imageName)
            .WithName(containerName) //both WithName and WithContainerName are required as we need to know the container name while the container is not running too.
            .WithContainerName(containerName)
            .WithExternalPort(port)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(port, 1433)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer);

        if (func is not null)
        {
            builder = func(builder);
        }

        var container = builder.Build();
        _containers.Add(container);
        return container;
    }

    public IContainerEnvironmentBuilderStep WithRabbitMq()
    {
        int portServer = _rabbitMqServerPortCounter;
        int portManagementUi = _rabbitMqGuiPortCounter;
        Interlocked.Increment(ref _rabbitMqServerPortCounter);
        Interlocked.Increment(ref _rabbitMqGuiPortCounter);

        RabbitMqContainer = new ContainerBuilder()
            .WithName(GetNameSeed("myrabbitMq.star.localhost"))
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(portManagementUi, 15672)
            .WithPortBinding(portServer, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("Server startup complete"))
            .WithCleanUp(DoCleanUp)
            .Build();

        _containers.Add(RabbitMqContainer);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Webhook);
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Webhook = new DockerMockedServer<WebHookMockServerEndpoint>(GetNameSeed("webhook"), port, new WebHookMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Webhook);
    }

    public IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dawa);
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetNameSeed("dawa"), port, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroSearch);
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetNameSeed("ankiro-search"), port, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroManagement);
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(GetNameSeed("ankiro-management"), port, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroManagement);
    }

    public IContainerEnvironmentBuilder Build()
    {
        return this;
    }

    private IContainerEnvironmentBuilderStep WithCustomMockServer<T>(DockerMockedServer<T> component)
        where T : ICustomMockServerEndpoint
    {
        var configPath = Path.GetFullPath($"./Mappings/{component.Endpoint.ScriptFolder}/{component.Endpoint.ScriptSubFolder}");
        string mappingFile = Path.Combine(configPath, "mappings.json");
        string responseFile = Path.Combine(configPath, $"response{component.Endpoint.ResponseExtension}");
        if (!File.Exists(mappingFile))
        {
            throw new FileNotFoundException(mappingFile);
        }
        if (!File.Exists(responseFile))
        {
            throw new FileNotFoundException(responseFile);
        }

        //https://hub.docker.com/r/wiremock/wiremock
        IContainer container = new ContainerBuilder()
            .WithNetwork(_network)
            .WithImage("wiremock/wiremock:2.32.0-alpine")
            .WithName(component.Name)
            .WithPortBinding(component.ExternalPort, 8080)
            .WithExposedPort(component.ExternalPort)
            //.WithExposedPort(8443)
            //.WithCommand("--https-port", "8443")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(8080))
            .WithBindMount(mappingFile, "/home/wiremock/mappings/mappings.json", AccessMode.ReadWrite)
            .WithBindMount(responseFile, $"/home/wiremock/__files/response{component.Endpoint.ResponseExtension}", AccessMode.ReadWrite)
            .Build();
        _containers.Add(container);
        return this;
    }

    private void EnsureOnlyOneInstance<TEndpoint>(Func<IContainerEnvironmentBuilder, DockerMockedServer<TEndpoint>?> selector)
        where TEndpoint : ICustomMockServerEndpoint
    {
        if (selector(this) is not null)
        {
            throw new NotSupportedException("Only one instance of this mock can run");
        }
    }

    public string GetNameSeed(string containerName) => _randomSeed + containerName;

    public async Task StartAsync()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        await _sslTrustStore.CreateAsync().ConfigureAwait(false);

        List<Task> containerStartTask = _containers.Select(obj => obj.StartAsync()).ToList();
        await Task.WhenAll(containerStartTask);
    }
}