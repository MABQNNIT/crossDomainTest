using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;
using System.IO;
using System.Linq;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ContainerEnvironmentBuilder
{
    private ContainerEnvironmentBuilder()
    {
        
    }

    public static ContainerEnvironmentBuilder Create()
    {
        return new ContainerEnvironmentBuilder().WithInit();
    }

    private const bool IsLocalHost = false;
    public static string GetRandomSuffix() => Guid.NewGuid().ToString("D").Substring(0, 6);
    public const string
        JobSearchDb = "jobsearch-db.star.localhost",
        ProfileDataDb = "profiledata-db.star.localhost",
    JobSearchWebApi = "jobsearch-webapi.star.localhost";

    private static readonly INetwork Network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName("cross-domain-test-network-" + GetRandomSuffix())
            .Build();
    private static readonly IVolume SSLTrustStore = new VolumeBuilder()
            .WithName("cross-domain-test-SSL-Trust-Store-" + Guid.NewGuid().ToString("D").Substring(0, 6))
            .Build();

    private readonly List<ContainerDefinition> _containers = new();

    public ContainerEnvironmentBuilder WithProfileData()
    {
        return WithDatabase("starplatform.azurecr.io/profiledata-db:1", ProfileDataDb, 1434);
    }
    private ContainerEnvironmentBuilder WithInit()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName("init-container")
            .WithCleanUp(true)
            .WithNetwork(Network)
            .WithVolumeMount(SSLTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public bool HasItem(Func<ContainerDefinition, bool> predicate) => _containers.Any(predicate);

    #region JobSearch
    public ContainerEnvironmentBuilder WithJobSearchDb()
    {
        return WithDatabase("starplatform.azurecr.io/jobsearch-db:1", JobSearchDb, 1435);
    }

    public ContainerEnvironmentBuilder WithJobSearchWebApi(DawaMockServerEndpoint? dawa = null, AnkiroMockServerEndpoint? ankiro = null)
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-webapi:latest-stable")
            .WithName(JobSearchWebApi)
            .WithCleanUp(true)
            .WithNetwork(Network)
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
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", dawa?.GetEndpoint().ToString())
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", ankiro?.GetEndpoint().ToString() )
            .WithPortBinding(5010, 443)
            .WithExposedPort(5010)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(SSLTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    public ContainerEnvironmentBuilder WithJobSearchEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/jobsearch-eksternedata-eventreceiver:latest-stable")
            .WithName("jobsearch-eksternedata-eventreceiver.star.localhost")
            .WithCleanUp(true)
            .WithNetwork(Network)
            .AddEventBrokerConfiguration()
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", Constants.GetJobSearchUserConnectionString(IsLocalHost))
            .WithEnvironment("CrossDomainTest_Enabled", "true")
            .WithEnvironment("CrossDomainTest_TestExecutorWebHost", Constants.CallbackUrl)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }
    #endregion

    #region EksternKommunikation
    public ContainerEnvironmentBuilder WithEksternKommunikationDb()
    {
        return WithDatabase("starplatform.azurecr.io/eksternkommunikation-db", "eksternkommunikation-db.star.localhost", 1437);
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationWebApi()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-webapi")
            .WithName("eksternkommunikation-webapi.star.localhost")
            .WithCleanUp(true)
            .WithNetwork(Network)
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
            .WithVolumeMount(SSLTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));

        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/eksternkommunikation-eventreceiver")
            .WithName("eksternkommunikation-eventreceiver.star.localhost")
            .WithCleanUp(true)
            .WithNetwork(Network)
            .AddEventBrokerConfiguration()
            .WithEnvironment("ConnectionStrings__EksternKommunikationUserConnectionString", Constants.GetEksternKommunikationUserConnectionString(IsLocalHost))
            .WithEnvironment("CrossDomainTest_Enabled", "true")
            .WithEnvironment("CrossDomainTest_TestExecutorWebHost", Constants.CallbackUrl)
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
            .WithName("eksternedata-eventpublisher.star.localhost")
            .WithCleanUp(true)
            .WithNetwork(Network)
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
        return WithDatabase("starplatform.azurecr.io/staging_dwh-db:latest-stable", "staging_dwh-db.star.localhost", 1436);
    }
    #endregion

    private ContainerEnvironmentBuilder WithDatabase(string imageName, string Name, int port)
    {
        IContainer container = new ContainerBuilder()
            .WithNetwork(Network)
            .WithImage(imageName)
            .WithName(Name)
            .WithCleanUp(true)
            .WithPortBinding(port, 1433)
            .WithExposedPort(port)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new SqlServerWaitStrategy()))
            .WithVolumeMount(SSLTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(new ContainerDefinition(container));
        return this;
    }

    public ContainerEnvironmentBuilder WithRabbitMq()
    {
        var container = new ContainerBuilder()
            .WithName("myrabbitMq.star.localhost")
            .WithNetwork(Network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(15672, 15672)
            .WithPortBinding(5672, 5672)
            .WithCleanUp(true)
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
            .WithNetwork(Network)
            .WithImage("wiremock/wiremock:2.32.0-alpine")
            .WithName(endpoint.ContainerName)
            .WithPortBinding(endpoint.Port, 8080)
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
        return new ContainerEnvironment(_containers, Network, SSLTrustStore);
    }

    private static async Task InstallCertificates(IContainer container)
    {
        await container.CopyFileAsync("/usr/local/share/ca-certificates/local-ca.crt", GetLocalCaCertificate()).ConfigureAwait(false);
        await container.CopyFileAsync("/usr/local/share/ca-certificates/stardfdg-ca.crt", GetStarDfdgCaCertificate()).ConfigureAwait(false);
        Console.WriteLine("CA-certificates copied into user store");
        List<string> updateCaCert = new List<string> { "apk update", "apk add ca-certificates", "apk add --no-cache icu-libs" }; //"rm -rf /var/cache/apk/*"
        await container.ExecAsync(updateCaCert).ConfigureAwait(false);
        await container.ExecAsync(new List<string> { "update-ca-certificates" }).ConfigureAwait(false);
        Console.WriteLine("CA-certificates updated");
    }
}