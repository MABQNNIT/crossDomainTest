using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; }
    public JobSearchEnvironment JobSearch { get; }
    public EksterneDataEnvironment EksterneData { get; }
    public EksternKommunikationEnvironment EksternKommunikation { get; }
    public IContainer? InitContainer { get; }
    public IContainer? RabbitMqContainer { get; }
    public MsSqlContainer? ProfileDataDbContainer { get; }
    IReadOnlyCollection<IContainer> Containers { get; }
    Task StartAsync();
    string GetUniqueName(string containerName);
    IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId);
}

public interface IContainerEnvironmentBuilderStep
{
    IContainerEnvironmentBuilderStep WithProfileData();
    IContainerEnvironmentBuilderStep WithJobSearchDb();
    IContainerEnvironmentBuilderStep WithJobSearchWebApi();
    IContainerEnvironmentBuilderStep WithJobSearchEventReceiver();
    IContainerEnvironmentBuilderStep WithEksternKommunikationDb();
    IContainerEnvironmentBuilderStep WithEksternKommunikationWebApi();
    IContainerEnvironmentBuilderStep WithEksternKommunikationEventReceiver();
    IContainerEnvironmentBuilderStep WithStagingDwh();
    IContainerEnvironmentBuilderStep WithRabbitMq();
    IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder);
    IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder);
    IContainerEnvironmentBuilder Build();
}

public class ContainerEnvironmentBuilder //consider implementing IAsyncDisposable
    : IContainerEnvironmentBuilderStep, IContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearchEnvironment JobSearch { get; private set; } = new("latest-stable", null, null, null);
    public EksterneDataEnvironment EksterneData { get; private set; } = new("latest-stable", null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; private set; } = new("12", null, null, null);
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

    private ContainerEnvironmentBuilder()
    {
        //Redirect logs using this: TestcontainersSettings.Logger = ...
        _randomSeed = Guid.NewGuid().ToString("D").Substring(0, 4) + "-";
        _network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(_randomSeed + "cross-domain-test-network")
            .Build();

        _sslTrustStore = new VolumeBuilder()
            .WithName(_randomSeed + "cross-domain-test-SSL-Trust-Store")
            .Build();
    }

    public static IContainerEnvironmentBuilderStep Create(bool includeInit = true)
    {
        return includeInit ? new ContainerEnvironmentBuilder().WithInit() : new ContainerEnvironmentBuilder();
    }

    public static IContainerEnvironmentBuilder CreateFullEnvironment()
    {
        return Create(includeInit: true)
            .WithProfileData()
            .WithStagingDwh()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithJobSearchEventReceiver()
            .Build();
    }

    public IContainerEnvironmentBuilderStep WithProfileData()
    {
        ProfileDataDbContainer = WithDatabase("starplatform.azurecr.io/profiledata-db:1", "ProfileData", GetUniqueName("profiledata-db.star.localhost"));
        return this;
    }
    private ContainerEnvironmentBuilder WithInit()
    {
        InitContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName(GetUniqueName("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        // this container is special and should not be added to the containers collection
        // _containers.Add(InitContainer);

        return this;
    }

    #region JobSearch
    public IContainerEnvironmentBuilderStep WithJobSearchDb()
    {
        JobSearch = JobSearch! with
        {
            Database = WithDatabase("starplatform.azurecr.io/jobsearch-db:1", "JobSearch", GetUniqueName("jobsearch-db.star.localhost"))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchWebApi()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);

        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{JobSearch.ImageVersion}")
            .WithName(GetUniqueName("jobsearch-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDbContainer!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            //.WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(port))
            .WithPortBinding(port, 443)
            .WithExposedPort(443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        JobSearch = JobSearch! with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:{JobSearch.ImageVersion}")
            .WithName(GetUniqueName("jobsearch-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .DependsOn(InitContainer)
            .DependsOn(JobSearch.Database)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        JobSearch = JobSearch! with
        {
            EventReceiver = container
        };

        return this;
    }
    #endregion

    #region EksternKommunikation
    public IContainerEnvironmentBuilderStep WithEksternKommunikationDb()
    {
        EksternKommunikation = EksternKommunikation! with
        {
            Database = WithDatabase($"starplatform.azurecr.io/eksternkommunikation-db:{EksternKommunikation.ImageVersion}", "EksternKommunikation", GetUniqueName("eksternkommunikation-db.star.localhost"))
        };
        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternKommunikationWebApi()
    {
        int port = _webApiPortCounter;
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-webapi:{EksternKommunikation.ImageVersion}")
            .WithName(GetUniqueName("eksternkommunikation-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDbContainer!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(port))
            .WithPortBinding(port, 443)
            .WithExposedPort(443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation! with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternKommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-eventreceiver:{EksternKommunikation.ImageVersion}")
            .WithName(GetUniqueName("eksternkommunikation-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation! with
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
            .WithName(GetUniqueName($"{batchJob.Name}-eksternedata-eventpublisher.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData!.Database!))
            .WithEnvironment("ConnectionStrings__BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData!.Database!))
            .WithEnvironment("CorrelationId", correlationId.ToString())
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .Build();

        EksterneData = EksterneData! with
        {
            EventPublisherBatchJob = container
        };

        return container;
    }
    public IContainerEnvironmentBuilderStep WithStagingDwh()
    {
        EksterneData = EksterneData! with
        {
            Database = WithDatabase($"starplatform.azurecr.io/staging_dwh-db:{EksterneData.ImageVersion}", "Staging_DWH", GetUniqueName("staging_dwh-db.star.localhost"))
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
            .Build();

        _containers.Add(container);
        return container;
    }

    public IContainerEnvironmentBuilderStep WithRabbitMq()
    {
        int portServer = _rabbitMqServerPortCounter;
        int portManagementUi = _rabbitMqGuiPortCounter;
        Interlocked.Increment(ref portServer);
        Interlocked.Increment(ref portManagementUi);

        RabbitMqContainer = new ContainerBuilder()
            .WithName(GetUniqueName("myrabbitMq.star.localhost"))
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(portManagementUi, 15672)
            .WithPortBinding(portServer, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new RabbitMqWaitStrategy()))
            .WithCleanUp(DoCleanUp)
            .Build();

        // Do not add this container to the collection
        // _containers.Add(RabbitMqContainer);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetUniqueName("dawa"), port, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetUniqueName("ankiro-search"), port, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(GetUniqueName("ankiro-management"), port, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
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
            .WithBindMount(mappingFile, "/home/wiremock/mappings/mappings.json", AccessMode.ReadWrite)
            .WithBindMount(responseFile, $"/home/wiremock/__files/response{component.Endpoint.ResponseExtension}", AccessMode.ReadWrite)
            .Build();

        _containers.Add(container);
        return this;
    }

    public string GetUniqueName(string containerName) => _randomSeed + containerName;

    public async Task StartAsync()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        await _sslTrustStore.CreateAsync().ConfigureAwait(false);

        List<Task> initialTasks = new();
        if (InitContainer is not null)
        {
            initialTasks.Add(InitContainer.StartAsync());
        }
        if (RabbitMqContainer is not null)
        {
            initialTasks.Add(RabbitMqContainer.StartAsync());
        }
        initialTasks.AddRange(_containers.OfType<MsSqlContainer>().Select(obj => obj.StartAsync()));
        await Task.WhenAll(initialTasks);

        List<Task> tasksRemaining = _containers.Where(container => container is not MsSqlContainer).Select(obj => obj.StartAsync()).ToList();
        await Task.WhenAll(tasksRemaining);
    }
}