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

internal class ContainerEnvironmentBuilder //TODO: consider implementing IAsyncDisposable
    : IContainerEnvironmentBuilderStep, IContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public DockerMockedServer<WebHookMockServerEndpoint>? Webhook { get; private set; }
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; private set; }
    public DockerMockedServer<JobnetMockServerEndpoint>? Jobnet { get; private set; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearchEnvironment JobSearch { get; private set; } = new("latest-stable", null, null, null);
    public EksterneDataEnvironment EksterneData { get; private set; } = new("latest-stable", null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; private set; } = new("14", null, null, null);
    public WebApiContainer? Lss { get; private set; }
    public IContainer? InitContainer { get; private set; }
    public IContainer? RabbitMqContainer { get; private set; }
    public MsSqlContainer? ProfileDataDbContainer { get; private set; }

    private readonly string _randomSeed;
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private readonly List<IContainer> _containers = new();
    public IReadOnlyCollection<IContainer> Containers => _containers;

    private const bool IsLocalHost = false;
    private const bool DoCleanUp = true;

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
        ProfileDataDbContainer = WithDatabase("starplatform.azurecr.io/profiledata-db:1", "ProfileData", GetNameSeed("profiledata-db.star.localhost"));
        return this;
    }

    public ContainerEnvironmentBuilder WithInit()
    {
        InitContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName(GetNameSeed("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        _containers.Add(InitContainer);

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
            .DependsOn(InitContainer)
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
            .DependsOn(InitContainer)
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
            .DependsOn(InitContainer)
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
            .WithImage("starplatform.azurecr.io/eksternkommunikation-eventreceiver:latest-stable")
            .WithName(GetNameSeed("eksternkommunikation-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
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

    private MsSqlContainer WithDatabase(string imageName, string databaseName, string containerName)
    {
        int port = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        var container = new MsSqlBuilder()
            .WithDatabase(databaseName)
            .WithNetwork(_network)
            .WithImage(imageName)
            .WithName(containerName) //both WithName and WithContainerName are required as we need to know the container name while the container is not running too.
            .WithContainerName(containerName)
            .WithExternalPort(port)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(port, 1433)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(InitContainer)
            .Build();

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

    public IContainerEnvironmentBuilderStep WithLss()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/lss-webapp:latest-stable")
            //.WithImage($"lss-webapp")
            .WithName(GetNameSeed("lss-webapp.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("AppSettings__LoginPath", "/Security/SamlReceiver")
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.LSSClientCertPassword)
            .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSCertSubjectName)
            .WithEnvironment("AppSettings__SamlHost", "amportalt13.startest.dk")
            .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            .WithEnvironment("AppSettings__WcfServiceAddress", Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpsEndpoint()))
            .WithEnvironment("AppSettings__JobSearch.BaseUrl", JobSearch.WebApi!.ToDockerHttpsEndpoint())
            .WithEnvironment("AppSettings__Ydelsesudstilling.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__Taxonomy.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__Kontaktforloeb.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__Borgerkommunikation.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__Virksomhedsindsats.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__VisiteringOgStatus.BaseUrl", "http://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__EksterneData.BaseUrl", "https://" + Dfdg?.Endpoint.GetEndpoint(Dfdg!.ToDockerHttpEndpoint()))
            .WithEnvironment("AppSettings__ExternalSystemUrl.JobnetGodkendelsesModul", Jobnet?.Endpoint.GetEndpoint(Jobnet!.ToDockerHttpsEndpoint()))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithResourceMapping(GetLSSClientCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(InitContainer)
            .Build();
        _containers.Add(container);

        Lss = container;
        return this;
    }

    public IContainerEnvironmentBuilderStep WithLssForSit()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/lss-webapp:latest-stable")
            //.WithImage($"lss-webapp")
            .WithName(GetNameSeed("lss-webapp.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.LSSClientCertPassword)
            .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSCertSubjectName)
            .WithEnvironment("AppSettings__SamlHost", "amportalt13.startest.dk")
            .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            .WithEnvironment("AppSettings__WcfServiceAddress", "serviceT13.startest.dk")
            .WithEnvironment("JobSearch.BaseUrl", "https://jobsearchT13.jobnettest.dk")
            .WithEnvironment("Ydelsesudstilling.BaseUrl", "https://ydelsesudstillingt13.startest.dk")
            .WithEnvironment("Taxonomy.BaseUrl", "https://taxonomyt13.startest.dk")
            .WithEnvironment("Kontaktforloeb.BaseUrl", "https://kontaktforloebt13.startest.dk")
            .WithEnvironment("Borgerkommunikation.BaseUrl", "https://borgerkommunikationt13.startest.dk")
            .WithEnvironment("Virksomhedsindsats.BaseUrl", "https://virksomhedsindsatsT13.startest.dk")
            .WithEnvironment("VisiteringOgStatus.BaseUrl", "https://visiteringogstatusT13.startest.dk")
            .WithEnvironment("EksterneData.BaseUrl", "https://eksternedatat13.startest.dk/")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithResourceMapping(GetLSSClientCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(InitContainer)
            .Build();
        _containers.Add(container);

        Lss = container;

        return this;
    }


    public IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Webhook);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Webhook = new DockerMockedServer<WebHookMockServerEndpoint>(GetNameSeed("webhook"), httpPort, httpsPort, new WebHookMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Webhook);
    }

    public IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dawa);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetNameSeed("dawa"), httpPort, httpsPort, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public IContainerEnvironmentBuilderStep WithMockServerDfdg(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dfdg);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dfdg = new DockerMockedServer<DfdgMockServerEndpoint>(GetNameSeed("dfdg"), httpPort, httpsPort, new DfdgMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dfdg);
    }

    public IContainerEnvironmentBuilderStep WithMockServerJobnet(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Jobnet);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Jobnet = new DockerMockedServer<JobnetMockServerEndpoint>(GetNameSeed("jobnet"), httpPort, httpsPort, new JobnetMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Jobnet);
    }

    public IContainerEnvironmentBuilderStep WithMockServerLegacy(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Legacy);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Legacy = new DockerMockedServer<LegacyMockServerEndpoint>(GetNameSeed("legacy"), httpPort, httpsPort, new LegacyMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Legacy);
    }


    public IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroSearch);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetNameSeed("ankiro-search"), httpPort, httpsPort, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroManagement);
        int httpPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(GetNameSeed("ankiro-management"), httpPort, httpsPort, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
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

        if (!File.Exists(mappingFile))
        {
            throw new FileNotFoundException(mappingFile);
        }
        var responseFiles = Directory.GetFiles(configPath).Where(x => !x.Equals(mappingFile)).ToArray();
        if (responseFiles.Length == 0)
        {
            throw new FileNotFoundException("Cannot find any response files");
        }

        //https://hub.docker.com/r/wiremock/wiremock
        var container = new ContainerBuilder()
            .WithNetwork(_network)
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
            //.WithCommand("--verbose")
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