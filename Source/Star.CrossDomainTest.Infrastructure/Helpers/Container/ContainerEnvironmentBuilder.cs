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

public class ContainerEnvironmentBuilder
{
    internal string RandomString { get; }
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private readonly List<ContainerDefinition> _containers = new();
    private const bool IsLocalHost = false;
    private const bool DoCleanUp = true;

    private static int _sqlPortCounter = 1434;
    private static int _rabbitMqGuiPortCounter = 15672;
    private static int _rabbitMqServerPortCounter = 5672;

    private readonly int
        _profileDataDbPort,
        _jobSearchDbPort,
        _eksternKommunikationDbPort,
        _stagingDwhDbPort,
        _rabbitMqServerPort,
        _rabbitMqGuiPort;

    public string
        JobSearchDb = "jobsearch-db.star.localhost",
        ProfileDataDb = "profiledata-db.star.localhost",
        JobSearchWebApi = "jobsearch-webapi.star.localhost";

    private ContainerEnvironmentBuilder()
    {
        RandomString = Guid.NewGuid().ToString("D").Substring(0, 4) + "-";
        _network = new NetworkBuilder()
                    .WithDriver(NetworkDriver.Bridge)
                    .WithName(RandomString + "cross-domain-test-network")
                    .Build();

        _sslTrustStore = new VolumeBuilder()
            .WithName(RandomString + "cross-domain-test-SSL-Trust-Store")
            .Build();

        _profileDataDbPort = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        _jobSearchDbPort = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        _eksternKommunikationDbPort = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        _stagingDwhDbPort = _sqlPortCounter;
        Interlocked.Increment(ref _sqlPortCounter);
        _rabbitMqGuiPort = _rabbitMqGuiPortCounter;
        Interlocked.Increment(ref _rabbitMqGuiPortCounter);
        _rabbitMqServerPort = _rabbitMqServerPortCounter;
        Interlocked.Increment(ref _rabbitMqServerPortCounter);
    }

    public static ContainerEnvironmentBuilder Create(bool includeInit = true)
    {
        return includeInit ? new ContainerEnvironmentBuilder().WithInit() : new ContainerEnvironmentBuilder();
    }

    public ContainerEnvironmentBuilder WithProfileData()
    {
        return WithDatabase("starplatform.azurecr.io/profiledata-db:1", ProfileDataDb, _profileDataDbPort);
    }
    private ContainerEnvironmentBuilder WithInit()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithUniqueName("init-container", RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public bool HasItem(Func<ContainerDefinition, bool> predicate) => _containers.Any(predicate);

    #region JobSearch
    public ContainerEnvironmentBuilder WithJobSearchDb()
    {
        return WithDatabase("starplatform.azurecr.io/jobsearch-db:1", JobSearchDb, _jobSearchDbPort);
    }

    public ContainerEnvironmentBuilder WithJobSearchWebApi(
        DawaMockServerEndpoint? dawa = null,
        AnkiroManagementMockServerEndpoint? ankiroManagement = null,
        AnkiroSearchMockServerEndpoint? ankiroSearch = null)
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-webapi:latest-stable")
            .WithUniqueName(JobSearchWebApi, RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration()
            .WithEnvironment("JobSearchUserConnectionString", Constants.GetJobSearchUserConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetProfileDataConnectionString(IsLocalHost))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", dawa?.GetEndpoint())
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", ankiroManagement?.GetEndpoint())
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", ankiroSearch?.GetEndpoint())
            .WithPortBinding(5010, 443)
            .WithExposedPort(5010)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    public ContainerEnvironmentBuilder WithJobSearchEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:latest-stable")
            .WithUniqueName("jobsearch-eksternedata-eventreceiver.star.localhost", RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration()
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetJobSearchUserConnectionString(IsLocalHost))
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    #endregion

    #region EksternKommunikation
    public ContainerEnvironmentBuilder WithEksternKommunikationDb()
    {
        return WithDatabase("starplatform.azurecr.io/eksternkommunikation-db", "eksternkommunikation-db.star.localhost", _eksternKommunikationDbPort);
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationWebApi()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-webapi")
            .WithUniqueName("eksternkommunikation-webapi.star.localhost", RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/local.pfx")
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", "1234")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:80;https://+:443")
            .AddEventBrokerConfiguration()
            .WithEnvironment("EksternKommunikationUserConnectionString", Constants.GetEksternKommunikationUserConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", Constants.GetProfileDataConnectionString(IsLocalHost))
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("ErrorHandling:ShowDetailsForUnhandledExceptions", "True")
            .WithPortBinding(5020, 443)
            .WithExposedPort(5020)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-eventreceiver")
            .WithUniqueName("eksternkommunikation-eventreceiver.star.localhost", RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration()
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetEksternKommunikationUserConnectionString(IsLocalHost))
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    #endregion

    #region EksterneData
    public ContainerEnvironmentBuilder WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId)
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternedata-eventpublisher:latest-stable")
            .WithUniqueName("eksternedata-eventpublisher.star.localhost", RandomString)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration()
            .WithEnvironment("BiStaging", Constants.GetStagingDwhConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__BiStaging", Constants.GetStagingDwhConnectionString(IsLocalHost))
            .WithEnvironment("CorrelationId", correlationId.ToString())
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    public ContainerEnvironmentBuilder WithStagingDwh()
    {
        return WithDatabase("starplatform.azurecr.io/staging_dwh-db:latest-stable", "staging_dwh-db.star.localhost", _stagingDwhDbPort);
    }
    #endregion

    private ContainerEnvironmentBuilder WithDatabase(string imageName, string name, int port)
    {
        IContainer container = new ContainerBuilder()
            .WithNetwork(_network)
            .WithImage(imageName)
            .WithUniqueName(name, RandomString)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(port, 1433)
            .WithExposedPort(port)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new SqlServerWaitStrategy()))
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));
        return this;
    }

    public ContainerEnvironmentBuilder WithRabbitMq()
    {
        var container = new ContainerBuilder()
            .WithUniqueName("myrabbitMq.star.localhost", RandomString)
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(_rabbitMqGuiPort, 15672)
            .WithPortBinding(_rabbitMqServerPort, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new RabbitMqWaitStrategy()))
            .WithCleanUp(DoCleanUp)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public ContainerEnvironmentBuilder WithCustomMockServer(ICustomMockServerEndpoint endpoint)
    {
        var configPath = Path.GetFullPath($"./Mappings/{endpoint.ServiceName}/{endpoint.Key}");
        string mappingFile = Path.Combine(configPath, "mappings.json");
        string responseFile = Path.Combine(configPath, $"response{endpoint.ResponseExtension}");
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
            .WithUniqueName(endpoint.ContainerName, RandomString)
            //.WithPortBinding(endpoint.Port, 8080)
            //.WithExposedPort(endpoint.Port)
            //.WithExposedPort(8443)
            //.WithCommand("--https-port", "8443")
            .WithBindMount(mappingFile, "/home/wiremock/mappings/mappings.json", AccessMode.ReadWrite)
            .WithBindMount(responseFile, $"/home/wiremock/__files/response{endpoint.ResponseExtension}", AccessMode.ReadWrite)
            .Build();

        _containers.Add(new ContainerDefinition(container));
        return this;
    }

    public ContainerEnvironment Build()
    {
        return new ContainerEnvironment(_containers, _network, _sslTrustStore);
    }
}