using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearchEnvironment? JobSearch { get; private set; }
    public EksterneDataEnvironment? EksterneData { get; private set; }
    public EksternKommunikationEnvironment? EksternKommunikation { get; private set; }
    public RabbitMqComponent? RabbitMqComponent { get; private set; }
    public IContainer? InitContainer { get; private set; }
    public IContainer? RabbitMqContainer { get; private set; }
    public IContainer? JobSearchContainer { get; private set; }
    public IContainer? JobSearchEventReceiverContainer { get; private set; }
    public IContainer? EksternKommunikationWebApiContainer { get; private set; }
    public IContainer? EksternKommunikationEventReceiverContainer { get; private set; }
    public IContainer? EksterneDataEventPublisherContainer { get; private set; }
    public IDBContainer? StagingDwhDBContainer { get; private set; }
    public IDBContainer? ProfileDataDBContainer { get; private set; }
    public IDBContainer? JobSearchDBContainer { get; private set; }
    public IDBContainer? EksternKommunikationDBContainer { get; private set; }

    private readonly string _randomString;
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private readonly List<ContainerDefinition> _containers = new();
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
        JobSearch = new JobSearchEnvironment(null, null, null);
        EksternKommunikation = new EksternKommunikationEnvironment(null, null, null);
        ProfileDataDBContainer = null;
        EksterneData = new EksterneDataEnvironment(null, null, null);
        _randomString = Guid.NewGuid().ToString("D").Substring(0, 4) + "-";
        _network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(_randomString + "cross-domain-test-network")
            .Build();

        _sslTrustStore = new VolumeBuilder()
            .WithName(_randomString + "cross-domain-test-SSL-Trust-Store")
            .Build();
    }

    public static ContainerEnvironmentBuilder Create(bool includeInit = true)
    {
        return includeInit ? new ContainerEnvironmentBuilder().WithInit() : new ContainerEnvironmentBuilder();
    }

    public static ContainerEnvironmentBuilder CreateFullEnvironment()
    {
        return Create(includeInit: true)
            .WithProfileData()
            .WithStagingDwh()
            .WithRabbitMq()
            .WithJobSearchDb()
            .WithJobSearchWebApi()
            .WithJobSearchEventReceiver();
    }

    public ContainerEnvironmentBuilder WithProfileData()
    {
        ProfileDataDBContainer = WithDatabase("starplatform.azurecr.io/profiledata-db:1", "ProfileData", GetUniqueName("profiledata-db.star.localhost"));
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
        _containers.Add(new ContainerDefinition(InitContainer));

        return this;
    }

    #region JobSearch
    public ContainerEnvironmentBuilder WithJobSearchDb()
    {
        JobSearchDBContainer = WithDatabase("starplatform.azurecr.io/jobsearch-db:1", "JobSearch", GetUniqueName("jobsearch-db.star.localhost"));
        return this;
    }

    public ContainerEnvironmentBuilder WithJobSearchWebApi()
    {
        JobSearchContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-webapi:latest-stable")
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
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDBContainer!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            .WithPortBinding(443, true)
            .WithExposedPort(443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(JobSearchContainer));

        JobSearch = JobSearch! with
        {
            WebApi = JobSearchContainer
        };

        return this;
    }
    public ContainerEnvironmentBuilder WithJobSearchEventReceiver()
    {
        JobSearchEventReceiverContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:latest-stable")
            .WithName(GetUniqueName("jobsearch-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .DependsOn(InitContainer)
            .DependsOn(JobSearchDBContainer)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(new ContainerDefinition(JobSearchEventReceiverContainer));

        JobSearch = JobSearch! with
        {
            EventReceiver = JobSearchEventReceiverContainer
        };

        return this;
    }
    #endregion

    #region EksternKommunikation
    public ContainerEnvironmentBuilder WithEksternKommunikationDb()
    {
        EksternKommunikationDBContainer = WithDatabase("starplatform.azurecr.io/eksternkommunikation-db", "EksternKommunikation", GetUniqueName("eksternkommunikation-db.star.localhost"));
        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationWebApi()
    {
        Interlocked.Increment(ref _webApiPortCounter);
        EksternKommunikationWebApiContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-webapi")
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
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileDataDBContainer!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithPortBinding(443, true)
            .WithExposedPort(443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(EksternKommunikationWebApiContainer));

        EksternKommunikation = EksternKommunikation! with
        {
            WebApi = EksternKommunikationWebApiContainer
        };

        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationEventReceiver()
    {
        EksternKommunikationEventReceiverContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-eventreceiver")
            .WithName(GetUniqueName("eksternkommunikation-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .Build();
        _containers.Add(new ContainerDefinition(EksternKommunikationEventReceiverContainer));

        EksternKommunikation = EksternKommunikation! with
        {
            EventReceiver = EksternKommunikationEventReceiverContainer
        };

        return this;
    }
    #endregion

    #region EksterneData
    public ContainerDefinition WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId)
    {
        EksterneDataEventPublisherContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternedata-eventpublisher:latest-stable")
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
            EventPublisherBatchJob = EksterneDataEventPublisherContainer
        };

        return new ContainerDefinition(EksterneDataEventPublisherContainer);
    }
    public ContainerEnvironmentBuilder WithStagingDwh()
    {
        StagingDwhDBContainer = WithDatabase("starplatform.azurecr.io/staging_dwh-db:latest-stable", "Staging_DWH", GetUniqueName("staging_dwh-db.star.localhost"));
        return this;
    }
    #endregion

    private IDBContainer WithDatabase(string imageName, string database, string containerName)
    {
        DBContainerBuilder dBContainerBuilder= new DBContainerBuilder();
        IDBContainer dbcontainer = (IDBContainer)dBContainerBuilder
            .WithDatabaseName(database)
            .WithNetwork(_network)
            .WithImage(imageName)
            .WithName(containerName)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(1433, true)
            .WithExposedPort(1433)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new SqlServerWaitStrategy()))
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        return dbcontainer;
    }

    public ContainerEnvironmentBuilder WithRabbitMq()
    {
        var RabbitMqContainer = new ContainerBuilder()
            .WithName(GetUniqueName("myrabbitMq.star.localhost"))
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(15672, true)
            .WithPortBinding(5672, true)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new RabbitMqWaitStrategy()))
            .WithCleanUp(DoCleanUp)
            .Build();
        _containers.Add(new ContainerDefinition(RabbitMqContainer));
        return this;
    }

    public ContainerEnvironmentBuilder WithMockServerDawa(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetUniqueName("dawa"), port, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public ContainerEnvironmentBuilder WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetUniqueName("ankiro-search"), port, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public ContainerEnvironmentBuilder WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(GetUniqueName("ankiro-management"), port, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroManagement);
    }

    private ContainerEnvironmentBuilder WithCustomMockServer<T>(DockerMockedServer<T> component) 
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

        _containers.Add(new ContainerDefinition(container));
        return this;
    }

    public string GetUniqueName(string containerName) => _randomString + containerName;

    public ContainerEnvironment Build()
    {
        return new ContainerEnvironment(_containers, _network, _sslTrustStore);
    }
}