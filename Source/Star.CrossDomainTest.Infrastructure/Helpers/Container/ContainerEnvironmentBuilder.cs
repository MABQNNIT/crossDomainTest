using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public record RabbitMqComponent(string Name, int ServerPort, int ManagementPort);
public record DockerComponentWithPort(string Name, int ExternalPort);

public interface ILocalEndpoint
{
    string ToLocalHttpEndpoint();
}
public record DockerMockedServer<T>(string Name, int ExternalPort, T Endpoint) : ILocalEndpoint
    where T : ICustomMockServerEndpoint
{
    private const int WireMockDefaultPort = 8080;
    public string ToDockerHttpEndpoint() => new($"http://{Name}:{WireMockDefaultPort}/");
    public string ToLocalHttpEndpoint() => new($"http://localhost:{ExternalPort}/");
}

public record DockerDatabaseComponent(string Name, int ExternalPort, string DatabaseName);
public record DockerComponent(string Name);
public record BatchJobDockerComponent(string Name);
public record JobSearch(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, DockerComponent? EventReceiver);
public record EksterneData(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, BatchJobDockerComponent? EventPublisherBatchJob);
public record EksternKommunikation(DockerComponentWithPort? WebApi, DockerDatabaseComponent? Database, DockerComponent? EventReceiver);

public class ContainerEnvironmentBuilder
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearch? JobSearch { get; private set; }
    public EksterneData? EksterneData { get; private set; }
    public DockerDatabaseComponent? ProfileData { get; private set; }
    public EksternKommunikation? EksternKommunikation { get; private set; }
    public RabbitMqComponent? RabbitMqComponent { get; private set; }

    private readonly string _randomString;
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private readonly List<ContainerDefinition> _containers = new();
    private const bool IsLocalHost = false;
    private const bool DoCleanUp = true;

    private static int _wireMockPortCounter = 8080;
    private static int _sqlPortCounter = 1434;
    private static int _webApiPortCounter = 5010;
    private static int _rabbitMqGuiPortCounter = 15672;
    private static int _rabbitMqServerPortCounter = 5672;

    private ContainerEnvironmentBuilder()
    {
        JobSearch = new JobSearch(null, null, null);
        EksternKommunikation = new EksternKommunikation(null, null, null);
        ProfileData = null;
        EksterneData = new EksterneData(null, null, null);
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
        ProfileData = new DockerDatabaseComponent(GetUniqueName("profiledata-db.star.localhost"), _sqlPortCounter, "ProfileData");
        Interlocked.Increment(ref _sqlPortCounter);
        return WithDatabase("starplatform.azurecr.io/profiledata-db:1", ProfileData);
    }
    private ContainerEnvironmentBuilder WithInit()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName(GetUniqueName("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    #region JobSearch
    public ContainerEnvironmentBuilder WithJobSearchDb()
    {
        JobSearch = JobSearch! with
        {
            Database = new DockerDatabaseComponent(GetUniqueName("jobsearch-db.star.localhost"), _sqlPortCounter, "JobSearch")
        };
        Interlocked.Increment(ref _sqlPortCounter);
        return WithDatabase("starplatform.azurecr.io/jobsearch-db:1", JobSearch.Database);
    }

    public ContainerEnvironmentBuilder WithJobSearchWebApi()
    {
        JobSearch = JobSearch! with
        {
            WebApi = new DockerComponentWithPort(GetUniqueName("jobsearch-webapi.star.localhost"), _webApiPortCounter)
        };
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-webapi:latest-stable")
            .WithName(JobSearch.WebApi.Name)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileData!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            .WithPortBinding(JobSearch.WebApi.ExternalPort, 443)
            .WithExposedPort(JobSearch.WebApi.ExternalPort)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    public ContainerEnvironmentBuilder WithJobSearchEventReceiver()
    {
        JobSearch = JobSearch! with
        {
            EventReceiver = new DockerComponent(GetUniqueName("jobsearch-eksternedata-eventreceiver.star.localhost"))
        };
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:latest-stable")
            .WithName(JobSearch.EventReceiver.Name)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetConnectionString(IsLocalHost, JobSearch!.Database!))
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    #endregion

    #region EksternKommunikation
    public ContainerEnvironmentBuilder WithEksternKommunikationDb()
    {
        EksternKommunikation = EksternKommunikation! with
        {
            Database = new DockerDatabaseComponent(GetUniqueName("eksternkommunikation-db.star.localhost"), _sqlPortCounter, "EksternKommunikation")
        };
        Interlocked.Increment(ref _sqlPortCounter);
        return WithDatabase("starplatform.azurecr.io/eksternkommunikation-db", EksternKommunikation.Database);
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationWebApi()
    {
        EksternKommunikation = EksternKommunikation! with
        {
            WebApi = new DockerComponentWithPort(GetUniqueName("eksternkommunikation-webapi.star.localhost"), _webApiPortCounter)
        };
        Interlocked.Increment(ref _webApiPortCounter);
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-webapi")
            .WithName(EksternKommunikation.WebApi.Name)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetConnectionString(IsLocalHost, ProfileData!))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithPortBinding(EksternKommunikation.WebApi.ExternalPort, 443)
            .WithExposedPort(EksternKommunikation.WebApi.ExternalPort)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationEventReceiver()
    {
        EksternKommunikation = EksternKommunikation! with
        {
            EventReceiver = new DockerComponent(GetUniqueName("eksternkommunikation-eventreceiver.star.localhost"))
        };
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-eventreceiver")
            .WithName(EksternKommunikation.EventReceiver.Name)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetConnectionString(IsLocalHost, EksternKommunikation!.Database!))
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    #endregion

    #region EksterneData
    public ContainerDefinition WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId)
    {
        EksterneData = EksterneData! with
        {
            EventPublisherBatchJob = new BatchJobDockerComponent(GetUniqueName($"{batchJob.Name}-eksternedata-eventpublisher.star.localhost"))
        };
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternedata-eventpublisher:latest-stable")
            .WithName(EksterneData.EventPublisherBatchJob.Name)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetUniqueName)
            .WithEnvironment("BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData!.Database!))
            .WithEnvironment("ConnectionStrings__BiStaging", Constants.GetConnectionString(IsLocalHost, EksterneData!.Database!))
            .WithEnvironment("CorrelationId", correlationId.ToString())
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .Build();
        return new ContainerDefinition(container);
    }
    public ContainerEnvironmentBuilder WithStagingDwh()
    {
        EksterneData = EksterneData! with
        {
            Database = new DockerDatabaseComponent(GetUniqueName("staging_dwh-db.star.localhost"), _sqlPortCounter, "Staging_DWH")
        };
        Interlocked.Increment(ref _sqlPortCounter);
        return WithDatabase("starplatform.azurecr.io/staging_dwh-db:latest-stable", EksterneData.Database);
    }
    #endregion

    private ContainerEnvironmentBuilder WithDatabase(string imageName, DockerDatabaseComponent component)
    {
        IContainer container = new ContainerBuilder()
            .WithNetwork(_network)
            .WithImage(imageName)
            .WithName(component.Name)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(component.ExternalPort, 1433)
            .WithExposedPort(component.ExternalPort)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new SqlServerWaitStrategy()))
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));
        return this;
    }

    public ContainerEnvironmentBuilder WithRabbitMq()
    {
        RabbitMqComponent = new RabbitMqComponent(GetUniqueName("myrabbitMq.star.localhost"), _rabbitMqServerPortCounter, _rabbitMqGuiPortCounter);
        Interlocked.Increment(ref _rabbitMqServerPortCounter);
        Interlocked.Increment(ref _rabbitMqGuiPortCounter);

        var container = new ContainerBuilder()
            .WithName(RabbitMqComponent.Name)
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(RabbitMqComponent.ManagementPort, 15672)
            .WithPortBinding(RabbitMqComponent.ServerPort, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new RabbitMqWaitStrategy()))
            .WithCleanUp(DoCleanUp)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public ContainerEnvironmentBuilder WithDawaMockServer(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetUniqueName("dawa"), port, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public ContainerEnvironmentBuilder WithAnkiroSearchMockServer(string scriptSubFolder)
    {
        int port = _wireMockPortCounter;
        Interlocked.Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetUniqueName("ankiro-search"), port, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public ContainerEnvironmentBuilder WithAnkiroManagementMockServer(string scriptSubFolder)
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

    public bool HasItem(Func<ContainerDefinition, bool> predicate) => _containers.Any(predicate);
}