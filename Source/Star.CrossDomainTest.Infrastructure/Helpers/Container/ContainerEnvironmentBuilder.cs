using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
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
    private const bool IsLocalHost = false;
    public static string GetRandomSuffix() => Guid.NewGuid().ToString("D").Substring(0, 6);
    public const string
        JobSearchDb = "jobsearch-db",
        ProfileDataDb = "profiledata-db";

    private static readonly INetwork Network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName("cross-domain-test-network-" + GetRandomSuffix())
            .Build();

    private readonly List<ContainerDefinition> _containers = new();

    public ContainerEnvironmentBuilder WithProfileData()
    {
        return WithDatabase(ProfileDataDb, 1434);
    }

    public bool HasItem(Func<ContainerDefinition, bool> predicate) => _containers.Any(predicate);

    #region JobSearch
    public ContainerEnvironmentBuilder WithJobSearchDb()
    {
        return WithDatabase(JobSearchDb, 1435);
    }

    public ContainerEnvironmentBuilder WithJobSearchWebApi(DawaMockServerEndpoint? dawa = null, AnkiroMockServerEndpoint? ankiro = null)
    {
        var container = new ContainerBuilder()
            .WithImageAndName("jobsearch-webapi")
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
            .Build();
        _containers.Add(new ContainerDefinition(container, InstallCertificates));

        return this;
    }

    public ContainerEnvironmentBuilder WithJobSearchEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImageAndName("jobsearch-eksternedata-eventreceiver")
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
        return WithDatabase("eksternkommunikation-db", 1437);
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationWebApi()
    {
        var container = new ContainerBuilder()
            .WithImageAndName("eksternkommunikation-webapi")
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
            .Build();
        _containers.Add(new ContainerDefinition(container, InstallCertificates));

        return this;
    }

    public ContainerEnvironmentBuilder WithEksternKommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImageAndName("eksternkommunikation-eventreceiver")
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
            .WithImageAndName("eksternedata-eventpublisher")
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
        return WithDatabase("staging_dwh-db", 1436);
    }
    #endregion

    private ContainerEnvironmentBuilder WithDatabase(string imageName, int port)
    {
        IContainer container = new ContainerBuilder()
            .WithNetwork(Network)
            .WithImageAndName(imageName)
            .WithPortBinding(port, 1433)
            .WithExposedPort(port)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new SqlServerWaitStrategy()))
            .Build();

        _containers.Add(new ContainerDefinition(container, InstallCertificates));
        return this;
    }

    public ContainerEnvironmentBuilder WithRabbitMq()
    {
        var container = new ContainerBuilder()
            .WithName("myrabbitMq")
            .WithNetwork(Network)
            .WithImage("rabbitmq:management")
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
            .WithExposedPort(8080)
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
        return new ContainerEnvironment(_containers, Network);
    }

    private static async Task InstallCertificates(IContainer container)
    {
        await container.CopyFileAsync("/usr/local/share/ca-certificates/local-ca.crt", GetLocalCaCertificate()).ConfigureAwait(IsLocalHost);
        await container.CopyFileAsync("/usr/local/share/ca-certificates/stardfdg-ca.crt", GetStarDfdgCaCertificate()).ConfigureAwait(IsLocalHost);

        List<string> updateCaCert = new List<string> { "apk update", "apk add ca-certificates", "apk add --no-cache icu-libs", "rm -rf /var/cache/apk/*" };
        await container.ExecAsync(updateCaCert).ConfigureAwait(false);
        await container.ExecAsync(new List<string> { "update-ca-certificates" }).ConfigureAwait(false);
    }
}