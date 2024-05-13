using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.EksterneData.CrossDomainTest;
using Star.Foundation.Framework.CodeListEnums;
using Star.Foundation.TestFramework.Authorization;
using Star.VirksomhedsIndsats.CrossDomainTest;
using System.Security.Cryptography.X509Certificates;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilder, IAsyncDisposable
{
    public const string InitContainer = "init-container";
    private const bool IsLocalHost = false;
    private const bool DoCleanUp = true;
    private const string
        SecretTaxo = "FIG58wIi2zq2VD93",
        SecretYdelsesudstilling = "FIG58wIi2zq2VD94",
        SecretEksterneData = "FIG58wIi2zq2VD96";
    private readonly IList<StarApplication> _applications = new List<StarApplication>();
    private readonly HashSet<string> _builtDependencies = new();
    private readonly ContainerEnvironment _containerEnvironment = new();
    private readonly List<IContainer> _containers = new();
    private readonly IList<DatabaseSeed> _databaseSeeds = new List<DatabaseSeed>();
    private readonly IList<DatabaseFiles> _dataFilesList = new List<DatabaseFiles>();
    private readonly List<Action<IEnumerable<StarApplication>>> _eventReceiverActions = new();
    private readonly INetwork _network;
    private readonly IVolume _sslTrustStore;
    private bool _disposed;
    private IContainer? _initContainer;
    private bool _networkCreated;
    private bool _sslTrustStoreCreated;

    internal ContainerEnvironmentBuilder()
    {
        //For at sikre at alle containers kan kalde hinanden giver vi dem alle et fællesnetværk vi explicit laver her
        _network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(GetName("cross-domain-test-network", false))
            .WithCleanUp(DoCleanUp)
            .Build();

        //For at sikre at alle containers har ssl certifikater og trust mellem hindanden opsætter vi et store some vi populerer med InitContainer der deles mellem all containers
        _sslTrustStore = new VolumeBuilder()
            .WithName(GetName("cross-domain-test-ssl-trust-store", false))
            .Build();

        StarLogger.Instance.MinLogLevel = LogLevel.Warning;
        TestcontainersSettings.Logger = StarLogger.Instance;

        //Init container populere SSL store før andre containers bliver givet det.
        AddInitContainer();

        var sqlServerContainerName = GetName("sql-server");
        var sqlPort = PortManager.Instance.GetIncrementedSqlPort(sqlServerContainerName);
        var sqlContainer = WithSqlServer(sqlPort, sqlServerContainerName);
        _containerEnvironment.DatabaseServer = new DatabaseServer(sqlContainer, sqlPort, sqlServerContainerName);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        var tasks = _containers.Select(container => container.DisposeAsync().AsTask()).ToArray();
        await Task.WhenAll(tasks);

        if (_networkCreated)
        {
            await _network.DeleteAsync().ConfigureAwait(false);
        }

        await _network.DisposeAsync().ConfigureAwait(false);

        if (_sslTrustStoreCreated)
        {
            await _sslTrustStore.DeleteAsync();
        }

        await _sslTrustStore.DisposeAsync();

        _disposed = true;
    }

    public IContainerEnvironmentBuilder WithTaxonomy()
    {
        _applications.Add(StarApplication.Taxonomy);
        WithTaxonomyDb();
        WithTaxonomyWebApi();

        return this;
    }

    public IContainerEnvironmentBuilder WithTaxonomyAdmin()
    {
        WithTaxonomyAdminBff();
        WithTaxonomyAdminUi();

        return this;
    }

    bool _isIamInitialized = false;
    private IContainerEnvironmentBuilder WithFullIam()
    {
        if (_isIamInitialized)
        {
            return this;
        }

        WithIdentityServer();
        WithAuthAccess();
        WithMedlemskabstilknytning();
        WithApiGateway();
        _isIamInitialized = true; //IAM might be requested to be setup multiple times, but we only want to do it once

        return this;
    }

    private void WithIdentityServer()
    {
        WithIdentityServerDb();
        WithIdentityServerDbSeeder();
        WithIdentityServerWebApi();
    }

    private void WithAuthAccess()
    {
        WithAuthAccessDb();
        WithAuthAccessWebApi();
        WithEventReceiver(StarApplication.EksternKommunikation, WithAuthAccessEngineEventReceiver);
    }

    private void WithMedlemskabstilknytning()
    {
        WithMedlemskabstilknytningDb();
        WithMedlemskabstilknytningWebApi();
        WithEventReceiver(StarApplication.Borgerkommunikation, WithMedlemskabstilknytningEventReceiver);
    }

    public IContainerEnvironmentBuilder WithStarLogin()
    {
        WithStarLoginUI();
        //WithStarLoginCertificateOidcDb();
        //WithStarLoginCertificateOidc();

        return this;
    }

    public IContainerEnvironmentBuilder WithJobSearch()
    {
        _applications.Add(StarApplication.JobSearch);
        WithJobSearchDb();
        WithJobSearchWebApi();
        WithEventReceiver(StarApplication.JobSearch, WithJobSearchEventReceiver);
        WithJobSearchBatchJobRunner();

        return this;
    }

    public IContainerEnvironmentBuilder WithBorgerindsats()
    {
        _applications.Add(StarApplication.Borgerindsats);
        WithBorgerindsatsDb();
        WithBorgerindsatsWebApi();
        WithEventReceiver(StarApplication.Borgerindsats, WithBorgerindsatsEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithEksternKommunikation()
    {
        _applications.Add(StarApplication.EksternKommunikation);
        WithEksternKommunikationDb();
        WithEksternKommunikationWebApi();
        WithEventReceiver(StarApplication.EksternKommunikation, WithEksternKommunikationEventReceiver);
        WithEksternkommunikationFromFoundationEventReceiver();
        WithEksternkommunikationQueuedMessageDispatchService();

        return this;
    }

    public IContainerEnvironmentBuilder WithBorgerkommunikation()
    {
        _applications.Add(StarApplication.Borgerkommunikation);
        WithBorgerkommunikationDb();
        WithBorgerkommunikationWebApi();
        WithEventReceiver(StarApplication.Borgerkommunikation, WithBorgerkommunikationEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithVisiteringOgStatus()
    {
        _applications.Add(StarApplication.VisiteringOgStatus);
        WithVisiteringOgStatusDb();
        WithVisiteringOgStatusWebApi();

        WithEventReceiver(StarApplication.VisiteringOgStatus, WithVisiteringOgStatusEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithYdelsesudstilling()
    {
        _applications.Add(StarApplication.Ydelsesudstilling);
        WithFullIam();
        WithYdelsesudstillingDb();
        WithYdelsesudstillingWebApi();

        WithEventReceiver(StarApplication.Ydelsesudstilling, WithYdelsesudstillingEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithKontaktforloeb()
    {
        _applications.Add(StarApplication.Kontaktforloeb);
        WithKontaktforloebDb();
        WithKontaktforloebWebApi();
        WithEventReceiver(StarApplication.Kontaktforloeb, WithKontaktforloebEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithMatch()
    {
        _applications.Add(StarApplication.Match);
        WithMatchDb();
        WithMatchWebApi();

        return this;
    }

    public IContainerEnvironmentBuilder WithKomposit()
    {
        _applications.Add(StarApplication.Komposit);
        WithKompositDb();
        WithKompositWebApi();

        return this;
    }

    public IContainerEnvironmentBuilder WithVirksomhedsindsats()
    {
        _applications.Add(StarApplication.Virksomhedsindsats);
        WithVirksomhedsIndsatsDb();
        WithVirksomhedsIndsatsWebApi();
        WithEventReceiver(StarApplication.Virksomhedsindsats, WithVirksomhedsIndsatsEventReceiver);

        return this;
    }

    public IContainerEnvironmentBuilder WithEksterneData()
    {
        _applications.Add(StarApplication.EksterneData);
        WithFullIam();
        WithEksterneDataDb();
        WithStagingDwhDb();
        WithEksterneDataWebApi();
        WithEksterneDataEventPublisher();

        return this;
    }

    public IContainerEnvironmentBuilder WithLss()
    {
        var container = new WebAppBuilder()
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.JobSearch.WebApi)
            .DependsOnExpression(() => _containerEnvironment.EksternKommunikation.WebApi)
            .DependsOnExpression(() => _containerEnvironment.Ydelsesudstilling.WebApi)
            //.DependsOnExpression(() => _containerEnvironment.Taxonomy.WebApi)  //TODO: wait for this to be included correctly in crossdomaintest (NOT "Legacy")
            .DependsOnExpression(() => _containerEnvironment.Kontaktforloeb.WebApi)
            .DependsOnExpression(() => _containerEnvironment.Borgerkommunikation.WebApi)
            .DependsOnExpression(() => _containerEnvironment.VirksomhedsIndsats.WebApi)
            .DependsOnExpression(() => _containerEnvironment.EksterneData.WebApi)
            .DependsOnExpression(() => _containerEnvironment.Borgerindsats.WebApi)
            .WithImage("starplatform.azurecr.io/lss-webapp:latest-stable")
            .AddLogConfiguration("lss")
            .WithName(GetName("lss-webapp"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("IgnoreClientCertificate", "true")
            .WithEnvironment("AppSettings__LoginPath", "/Security/SamlReceiver")
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.LSSClientCertInfo.Password)
            .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSClientCertInfo.SubjectName)
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
            .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            .WithEnvironment("AppSettings__WcfServiceAddress", _containerEnvironment.Dfdg!.ToDockerHttpsEndpoint(false))
            .WithEnvironment("AppSettings__JobSearch.BaseUrl",
                _containerEnvironment.JobSearch.WebApi!.ToDockerHttpsEndpoint())
            .WithEnvironment("AppSettings__Ydelsesudstilling.BaseUrl", "https://" + GetName("ydelsesudstilling-webapi"))
            .WithEnvironment("AppSettings__Taxonomy.BaseUrl",
                "http://" + _containerEnvironment.Legacy!.ToDockerHttpEndpoint(false))
            .WithEnvironment("AppSettings__Kontaktforloeb.BaseUrl", "https://" + GetName("kontaktforloeb-webapi"))
            .WithEnvironment("AppSettings__Eksternkommunikation.BaseUrl",
                "https://" + GetName("eksternkommunikation-webapi"))
            .WithEnvironment("AppSettings__Borgerkommunikation.BaseUrl",
                "https://" + GetName("borgerkommunikation-webapi"))
            .WithEnvironment("AppSettings__Virksomhedsindsats.BaseUrl",
                "https://" + GetName("virksomhedsindsats-webapi"))
            .WithEnvironment("AppSettings__VisiteringOgStatus.BaseUrl",
                "https://" + GetName("visiteringogstatus-webapi"))
            .WithEnvironment("AppSettings__Borgerindsats.BaseUrl", "https://" + GetName("borgerindsats-webapi"))
            .WithEnvironment("AppSettings__EksterneData.BaseUrl", "https://" + GetName("eksternedata-webapi"))
            .WithEnvironment("AppSettings__ExternalSystemUrl.JobnetGodkendelsesModul",
                _containerEnvironment.JobnetData!.ToDockerHttpsEndpoint(false))
            .WithPortBinding(PortManager.Instance.GetIncrementedWebApiPort(GetName("lss-webapp")), 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithResourceMapping(GetLssClientCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containerEnvironment.Lss = _containerEnvironment.Lss with { WebApp = container };
        _containers.Add(container);
        return this;
    }

    public IContainerEnvironmentBuilder WithMockServerWebHook(string scriptSubFolder)
    {
        var webhookSeed = ContainerEnvironment.GenerateRandomSeed();

        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName($"webhook{webhookSeed}1"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName($"webhook{webhookSeed}2"));

        var webhook = new DockerMockedServer<WebHookMockServerEndpoint>(GetName($"webhook{webhookSeed}"), httpPort,
            httpsPort, new WebHookMockServerEndpoint(scriptSubFolder));
        _containerEnvironment.Webhooks.Add(webhook);
        return WithCustomMockServer(webhook);
    }

    public IContainerEnvironmentBuilder WithMockServerDawa(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dawa);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("dawa1"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("dawa2"));

        _containerEnvironment.Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetName("dawa"), httpPort,
            httpsPort, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.Dawa);
    }

    public IContainerEnvironmentBuilder WithMockServerDfdg(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dfdg);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("dfdg-http"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("dfdg-https"));

        _containerEnvironment.Dfdg = new DockerMockedServer<DfdgMockServerEndpoint>(GetName("dfdg"), httpPort,
            httpsPort, new DfdgMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.Dfdg);
    }

    public IContainerEnvironmentBuilder WithMockServerJobnet(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.JobnetData);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("jobnet-http"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("jobnet-https"));

        _containerEnvironment.JobnetData = new DockerMockedServer<JobnetMockServerEndpoint>(GetName("jobnet"), httpPort,
            httpsPort, new JobnetMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.JobnetData);
    }

    public IContainerEnvironmentBuilder WithMockServerLegacy(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Legacy);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("legacy-http"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("legacy-https"));

        _containerEnvironment.Legacy = new DockerMockedServer<LegacyMockServerEndpoint>(GetName("legacy"), httpPort,
            httpsPort, new LegacyMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.Legacy);
    }

    public IContainerEnvironmentBuilder WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroSearch);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("ankiro-search-http"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("ankiro-search-https"));

        _containerEnvironment.AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(
            GetName("ankiro-search"), httpPort, httpsPort, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.AnkiroSearch);
    }

    public IContainerEnvironmentBuilder WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroManagement);
        var httpPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("ankiro-management-http"));
        var httpsPort = PortManager.Instance.GetIncrementedWireMockPort(GetName("ankiro-management-https"));

        _containerEnvironment.AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(
            GetName("ankiro-management"), httpPort, httpsPort, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(_containerEnvironment.AnkiroManagement);
    }

    public async Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        await SetupNetworkAndTrustStoreAsync();
        await StartDatabaseServerAndSeedAsync();

        //Set a breakpoint here to get a complete manual docker pull statement list.
        var fullDockerPullDebugString = string.Join(Environment.NewLine,
            _containers.Select(x => "docker pull " + x.Image.FullName).Distinct());
        Console.WriteLine("The following are the distinct Docker pull commands for the images:");
        Console.WriteLine(fullDockerPullDebugString);

        await onAfterDatabaseStartup(_containerEnvironment);

        await StartContainersAndObserveExitAsync();
        _containerEnvironment.Containers = new List<IContainer>(_containers).AsReadOnly();
        _containerEnvironment.Disposable = this;
        return _containerEnvironment;
    }

    private async Task SetupNetworkAndTrustStoreAsync()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        _networkCreated = true;
        await _sslTrustStore.CreateAsync().ConfigureAwait(false);
        _sslTrustStoreCreated = true;

        Console.WriteLine("Network and SSL Trust Store have been successfully created.");
    }

    private async Task StartDatabaseServerAndSeedAsync()
    {
        await StartDatabaseServer(_dataFilesList);
        await SeedDatabases(_databaseSeeds);

        Console.WriteLine("Database server has started and databases have been seeded successfully.");
    }

    private async Task StartContainersAndObserveExitAsync()
    {
        var cancellationTokenSource = new CancellationTokenSource();
        using var containerExitedObserver = ContainerExitedObserver.Start(_containers, cancellationTokenSource);

        foreach (var eventReceiverAction in _eventReceiverActions)
        {
            eventReceiverAction.Invoke(_applications);
        }

        try
        {
            var containerStartTasks = _containers.Select(obj => obj.StartAsync(cancellationTokenSource.Token)).ToList();
            await Task.WhenAll(containerStartTasks);
        }
        catch (Exception ex)
        {
            if (containerExitedObserver.ContainerExitedErrorMessage is not null)
            {
                throw new ContainerExitedException($"Container exited unexpectedly with the following error: {containerExitedObserver.ContainerExitedErrorMessage}", ex);
            }

            throw;
        }

        Console.WriteLine("Containers have been started successfully.");
    }

    private IContainerEnvironmentBuilder WithProfileData()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials);
        _containerEnvironment.ProfileDataDb =
            new DatabaseContext(_containerEnvironment.DatabaseServer, "ProfileData", credentialSet);
        _containerEnvironment.BrokerServicesDb =
            new DatabaseContext(_containerEnvironment.DatabaseServer, "BrokerServices", credentialSet);
        var databaseFiles1 =
            new DatabaseFiles($"starplatform.azurecr.io/profiledata-db:{ContainerEnvironment.ImageVersionGithub}",
                "BrokerServices", "BrokerServices.mdf", "BrokerServices_log.ldf", credentialSet);
        var databaseFiles2 =
            new DatabaseFiles($"starplatform.azurecr.io/profiledata-db:{ContainerEnvironment.ImageVersionGithub}",
                "ProfileData", "ProfileData.mdf", "ProfileData_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles1);
        _dataFilesList.Add(databaseFiles2);
        return this;
    }

    private void AddInitContainer()
    {
        _initContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp7")
            .WithName(GetName("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        _containers.Add(_initContainer);
    }

    private IContainerEnvironmentBuilder WithRedis()
    {
        var redisPort = PortManager.Instance.GetIncrementedRedisPort(GetName("redis"));

        var container = new ContainerBuilder()
            .WithName(GetName("redis"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/redis:7.2.2-alpine3.18")
            .WithPortBinding(redisPort, 6379)
            .WithWaitStrategy(Wait.ForUnixContainer())
            .WithResourceMapping(GetRedisStartupbash(), "/start_redis.sh")
            .WithResourceMapping(GetRedisConfiguration(), "/usr/local/etc/redis/redis.conf")
            .Build();

        _containers.Add(container);
        _containerEnvironment.Redis = _containerEnvironment.Redis with { Redis = container };
        return this;
    }

    private void WithApiGateway()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("apigateway"));

        // Define URLs
        var authorityUrl = _containerEnvironment.IdentityServer.ToDockerHttpEndpoint(GetName("identityserverbackend"));
        var taxonomyBackendUrl = _containerEnvironment.Taxonomy.ToDockerHttpEndpoint(GetName("taxonomy"));
        var ydelsesudstillingBackendUrl = _containerEnvironment.Ydelsesudstilling.ToDockerHttpEndpoint(GetName("ydelsesudstilling"));
        var eksterneDataBackendUrl = _containerEnvironment.EksterneData.ToDockerHttpEndpoint(GetName("eksternedata"));
        var validIssuer = _containerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(6001);

        // Define the builder and add environment variables
        var container = new WebApiBuilderApiGateWay(port)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.IdentityServer.WebApi)
            .WithImage($"starplatform.azurecr.io/apigateway:{_containerEnvironment.ApiGateway.ImageVersion}")
            .WithName(GetName("apigateway"))
            .WithCleanUp(DoCleanUp)
            .AddFeatures(true)
            .WithNetwork(_network)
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
            .WithEnvironment("DomainOptions__Settings__Ydelsesudstilling__Secret", SecretYdelsesudstilling)
            .WithEnvironment("DomainOptions__Settings__Ydelsesudstilling__Url", ydelsesudstillingBackendUrl)
            .WithEnvironment("DomainOptions__Settings__EksterneData__Secret", SecretEksterneData)
            .WithEnvironment("DomainOptions__Settings__EksterneData__Url", eksterneDataBackendUrl)
            .WithEnvironment("DomainOptions__Settings__Taxonomy__Secret", SecretTaxo)
            .WithEnvironment("DomainOptions__Settings__Taxonomy__Url", taxonomyBackendUrl)
            .WithEnvironment("taxonomysecret", SecretTaxo)
            .WithEnvironment("ydelsesudstillingdomainsecret", SecretYdelsesudstilling)
            .WithEnvironment("eksternedatadomainsecret", SecretEksterneData)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        // Update the environment and add the container
        _containerEnvironment.ApiGateway = _containerEnvironment.ApiGateway with { WebApi = container };
        _containers.Add(container);
    }


    private IContainerEnvironmentBuilder WithRabbitMq()
    {
        var portServer = PortManager.Instance.GetIncrementedRabbitMqServerPort(GetName("rabbitMq-portServer"));
        var portManagementUi = PortManager.Instance.GetIncrementedRabbitMqGuiPort(GetName("rabbitMq-portManagementUi"));

        var container = new ContainerBuilder()
            .WithName(GetName("myrabbitMq"))
            .WithNetwork(_network)
            .WithImage("starplatform.azurecr.io/rabbitmq:management")
            .WithPortBinding(portManagementUi, 15672)
            .WithPortBinding(portServer, 5672)
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilMessageIsLogged("Server startup complete")
                .AddCustomWaitStrategy(new RabbitUsersCreator(portManagementUi)))
            .WithCleanUp(DoCleanUp)
            .Build();

        _containerEnvironment.EventBroker = _containerEnvironment.EventBroker with { RabbitMq = container };
        _containers.Add(container);
        return this;
    }

    private IContainerEnvironmentBuilder WithEventReceiver(IEnumerable<EventReceiverArgs> args)
    {
        var list = args.ToList();

        foreach (var arg in list)
        {
            BeforeEventReceiverStartValidation(arg);
            var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);
            var container = new EventReceiverContainerBuilder()
                .DependsOnExpression(() => _initContainer)
                .DependsOnExpression(() => _containerEnvironment.DatabaseServer.Container)
                .DependsOnExpression(() => _containerEnvironment.EventBroker.RabbitMq)
                .WithImage(arg.ImageName)
                .WithName(GetName($"{arg.NameSeedPrefix}-{arg.Name}-eventreceiver"))
                .WithCleanUp(DoCleanUp)
                .AddLogConfiguration(arg.NameSeedPrefix + "-eventreceiver")
                .WithNetwork(_network)
                .AddEventBrokerSubscriberConfiguration(GetName)
                .WithEnvironment(arg.ConnectionStringConfigurationName,
                    arg.DatabaseContext!.GetConnectionString(IsLocalHost))
                .WithWaitStrategy(Wait.ForUnixContainer()
                    .AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
                .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
                .WithEnvironment("ClientCertPassword", cert.PasswordClearText)
                .WithEnvironments(arg.AdditionalEnvironmentVariables)
                .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
                .Build();
            _containers.Add(container);

            arg.InitializationAction?.Invoke(container);
        }

        return this;
    }

    private static void BeforeEventReceiverStartValidation(EventReceiverArgs arg)
    {
        if (arg.InitializationAction is null)
        {
            throw new ArgumentException(
                $"Cannot connect EventReceiver from image {arg.ImageName} to publisher application");
        }
    }

    private IContainerEnvironmentBuilder WithCustomMockServer<T>(DockerMockedServer<T> component)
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
            .WithCommand("--verbose")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .WithResourceMapping(keyStore, "/home/wiremock/keystore.jks")
            .WithCommand("--https-keystore", "/home/wiremock/keystore.jks")
            .WithCommand("--keystore-password", "password")
            .Build();
        _containers.Add(container);
        return this;
    }

    private static byte[] BuildKeyStore(byte[] certificateBytes, string? certificatePassword, string keyStorePassword)
    {
        var certs = new X509Certificate2Collection
        {
            new(certificateBytes, certificatePassword, X509KeyStorageFlags.Exportable)
        };
        return certs.Export(X509ContentType.Pkcs12, keyStorePassword)!;
    }

    private void EnsureOnlyOneInstance<TEndpoint>(Func<IContainerEnvironment, DockerMockedServer<TEndpoint>?> selector)
        where TEndpoint : ICustomMockServerEndpoint
    {
        if (selector(_containerEnvironment) is not null)
        {
            throw new NotSupportedException("Only one instance of this mock can run");
        }
    }

    private MsSqlContainer WithSqlServer(int port, string sqlServerContainerName)
    {
        var container = new MsSqlBuilder()
            .WithNetwork(_network)
            .WithImage("mcr.microsoft.com/mssql/server:2017-CU31-ubuntu-18.04")
            .WithName(sqlServerContainerName)
            .WithContainerName(sqlServerContainerName)
            .WithExternalPort(port)
            .WithExposedPort(port)
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("MSSQL_SA_PASSWORD", MsSqlBuilder.SaCredentials.Password)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(port, 1433)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithWaitStrategy(Wait.ForUnixContainer()
                .AddCustomWaitStrategy(new MsSqlBuilder.WaitUntil(MsSqlBuilder.SaCredentials)))
            .DependsOnExpression(() => _initContainer)
            .Build();
        _containers.Add(container);

        return container;
    }

    private static async Task SeedDatabases(IEnumerable<DatabaseSeed> databaseSeeds)
    {
        foreach (var databaseSeed in databaseSeeds)
        {
            var connectionString = databaseSeed.Database.GetConnectionString(true);
            await databaseSeed.InsertData(connectionString, new TestDataSecurityContext());
        }
    }

    private async Task StartDatabaseServer(IEnumerable<DatabaseFiles> dataFilesList)
    {
        await _containerEnvironment.DatabaseServer.Container.StartAsync();

        IEnumerable<Task> tasks = dataFilesList.Select(async item =>
        {
            var name = GetName($"{item.DatabaseName}_dbfiles");
            await using var container = new ContainerBuilder()
                .WithName(name)
                .WithImage(item.ImageName)
                .WithCleanUp(DoCleanUp)
                .WithImagePullPolicy(imagePullPolicy: PullPolicy.Always)
                .Build();

            await container.StartAsync();

            string[] files = [item.DataFile, item.LogFile];

            //Copy database files from source container to real sql server
            foreach (var file in files)
            {
                var sourceFileBytes = await container.ReadFileAsync($"/app/{file}");
                var destinationDataFilePath = $"/var/opt/mssql/data/{file}";
                await _containerEnvironment.DatabaseServer.Container.CopyAsync(sourceFileBytes, destinationDataFilePath);
            }

            var sql = item.GetCreateDatabaseScript(files[0], files[1]);
            await _containerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql, MsSqlBuilder.SaCredentials);

            try
            {
                var addLoginScriptBytes = await container.ReadFileAsync("/app/AddLogins.sql");
                var sql2 = Encoding.Default.GetString(addLoginScriptBytes);
                await _containerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql2, MsSqlBuilder.SaCredentials);
            }
            catch (FileNotFoundException e)
            {
                throw; // TODO: We do need this file but not all have implemented it.
            }

            foreach (var user in item.Credentials.GetAllUserNames())
            {
                var sql3 = $"EXEC sp_change_users_login 'Auto_Fix', '{user}';";
                await _containerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql3, MsSqlBuilder.SaCredentials);
            }
        });

        await Task.WhenAll(tasks);
        await _containerEnvironment.DatabaseServer.Container.GetExtendedEventWrapper().StartExtendedEvents();
    }

    private string GetName(string containerName, bool addDomainSuffix)
    {
        return _containerEnvironment.GetEnvironmentCode() + "-" + containerName +
               (addDomainSuffix ? ".star.localhost" : string.Empty);
    }

    private string GetName(string containerName)
    {
        return GetName(containerName, true);
    }

    private static IEnumerable<StarApplication> Concat(StarApplication publisherApplication, IEnumerable<StarApplication> publisherApplications)
    {
        yield return publisherApplication;
        foreach (var starApplication in publisherApplications)
        {
            yield return starApplication;
        }
    }

    #region Borgerindsats

    private void WithBorgerindsatsDb(bool seedDatabase = true)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Borgerindsats";
        _containerEnvironment.Borgerindsats = _containerEnvironment.Borgerindsats with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/borgerindsats-db:{_containerEnvironment.Borgerindsats.ImageVersion}",
                databaseName, "Borgerindsats.mdf", "Borgerindsats_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);

        if (seedDatabase)
        {
            _databaseSeeds.Add(new DatabaseSeed(_containerEnvironment.Borgerindsats.Database,
                (x, s) => new BorgerindsatsStaticTestDataCreatorFactory().Create(x).Create(s)));
        }
    }


    private void WithBorgerindsatsWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("borgerindsats-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/borgerindsats-webapi:{_containerEnvironment.Borgerindsats.ImageVersion}")
            .WithName(GetName("borgerindsats-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("borgerindsats")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Borgerindsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Borgerindsats = _containerEnvironment.Borgerindsats with
        {
            WebApi = container
        };
    }

    private IContainerEnvironmentBuilder WithBorgerindsatsEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.Borgerindsats = _containerEnvironment.Borgerindsats with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.Kontaktforloeb,
                cont => _containerEnvironment.Borgerindsats = _containerEnvironment.Borgerindsats with
                {
                    EventReceiverKontaktforloeb = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.Borgerindsats = _containerEnvironment.Borgerindsats with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/borgerindsats-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.Borgerindsats.ImageVersion}",
                "borgerindsats",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.Borgerindsats.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region Borgerkommunikation

    private void WithBorgerkommunikationDb(bool seedDatabase = true)
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Borgerkommunikation_User", "Borgerkommunikation_User123@"),
        //    DeployCredentials: new("Borgerkommunikation_Deploy", "Borgerkommunikation_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Borgerkommunikation";
        _containerEnvironment.Borgerkommunikation = _containerEnvironment.Borgerkommunikation with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/borgerkommunikation-db:{_containerEnvironment.Borgerkommunikation.ImageVersion}",
                databaseName, "BorgerKommunikation.mdf", "BorgerKommunikation_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);

        if (seedDatabase)
        {
            _databaseSeeds.Add(new DatabaseSeed(_containerEnvironment.Borgerkommunikation.Database,
                (x, s) => new BorgerkommunikationStaticTestDataCreatorFactory().Create(x).Create(s)));
        }
    }

    private void WithBorgerkommunikationWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("borgerkommunikation"));

        var container = new WebApiBuilderKyndryl(port)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .DependsOnExpression(() => _initContainer)
            .WithImage(
                $"starplatform.azurecr.io/borgerkommunikation-webapi:{_containerEnvironment.Borgerkommunikation.ImageVersion}")
            //.WithImage($"borgerkommunikation-webapi:latest") //til test lokalt
            .WithName(GetName("borgerkommunikation-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("borgerkommunikation")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Borgerkommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Borgerkommunikation = _containerEnvironment.Borgerkommunikation with
        {
            WebApi = container
        };
    }


    private IContainerEnvironmentBuilder WithBorgerkommunikationEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.EksterneData,
                cont => _containerEnvironment.Borgerkommunikation = _containerEnvironment.Borgerkommunikation with
                {
                    EventReceiverEksterneData = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.Borgerkommunikation = _containerEnvironment.Borgerkommunikation with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.Borgerindsats,
                cont => _containerEnvironment.Borgerkommunikation = _containerEnvironment.Borgerkommunikation with
                {
                    EventReceiverBorgerindsats = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/borgerkomm-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.Borgerkommunikation.ImageVersion}",
                //ImageName: $"borgerkomm-{x.GetValueForDockerImage()}-eventreceiver:latest",
                "borgerkomm",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.Borgerkommunikation.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region JobSearch

    private void WithJobSearchDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("JobSearch_user", "JobSearch_user123@"),
        //    DeployCredentials: new("JobSearch_Deploy", "JobSearch_Deploy123@"),
        //    BatchjobCredentials: new("Jobsearch_Batch", "Jobsearch_Batch123@")); //This user is likely not used in prod
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "JobSearch";
        _containerEnvironment.JobSearch = _containerEnvironment.JobSearch with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };
        var databaseFiles =
            new DatabaseFiles($"starplatform.azurecr.io/jobsearch-db:{_containerEnvironment.JobSearch.ImageVersion}",
                databaseName, "JobSearch.mdf", "JobSearch_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithJobSearchWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("jobsearch-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .DependsOnExpression(() => _initContainer)
            .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{_containerEnvironment.JobSearch.ImageVersion}")
            //.WithImage($"jobsearch-webapi:latest")
            .WithName(GetName("jobsearch-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("jobsearch")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("JobSearchUserConnectionString",
                _containerEnvironment.JobSearch.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint",
                _containerEnvironment.Dawa?.Endpoint.GetEndpoint(_containerEnvironment.Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress",
                _containerEnvironment.AnkiroManagement?.Endpoint.GetEndpoint(_containerEnvironment.AnkiroManagement
                    .ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress",
                _containerEnvironment.AnkiroSearch?.Endpoint.GetEndpoint(_containerEnvironment.AnkiroSearch
                    .ToDockerHttpEndpoint()))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.JobSearch = _containerEnvironment.JobSearch with
        {
            WebApi = container
        };
    }

    private void WithEventReceiver(StarApplication subscriberApplication,
        Func<StarApplication, StarApplication[], IContainerEnvironmentBuilder> getEventReciever)
    {
        _eventReceiverActions.Add(x =>
        {
            var applications = x.Where(y => y != subscriberApplication).ToList();
            if (applications.Any())
            {
                getEventReciever.Invoke(x.First(), x.Skip(1).ToArray());
            }
        });
    }

    private IContainerEnvironmentBuilder WithJobSearchEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            //StarApplication.EksterneData is temp unused qua DS-13378 { StarApplication.EksterneData, (cont) => JobSearch = JobSearch with { EksterneDataEventReceiver = cont } },
            {
                StarApplication.Borgerindsats,
                cont => _containerEnvironment.JobSearch =
                    _containerEnvironment.JobSearch with { BorgerIndsatsEventReceiver = cont }
            },
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.JobSearch = _containerEnvironment.JobSearch with
                {
                    BorgerKommunikationEventReceiver = cont
                }
            },
            {
                StarApplication.Taxonomy,
                cont => _containerEnvironment.JobSearch =
                    _containerEnvironment.JobSearch with { TaxonomyEventReceiver = cont }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.JobSearch = _containerEnvironment.JobSearch with
                {
                    VisiteringOgStatusEventReceiver = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/jobsearch-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.JobSearch.ImageVersion}",
                //ImageName: $"jobsearch-{x.GetValueForDockerImage()}-eventreceiver:latest",
                "jobsearch",
                "ConnectionStrings__JobSearchUserConnectionString", //BUG: when jobsearch image is updated to 2024-2, this should be updated as well --> ConnectionStrings__UserConnectionString
                _containerEnvironment.JobSearch.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    private void WithJobSearchBatchJobRunner()
    {
        var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);

        BuildBatchJobContainerDelegate func = (batchJobName, correlationId) =>
            new ContainerBuilder()
                .WithDependency(WithRabbitMq, _builtDependencies)
                .WithDependency(WithProfileData, _builtDependencies)
                .WithImage($"starplatform.azurecr.io/jobsearch-batchjobrunner:{_containerEnvironment.JobSearch.ImageVersion}")
                .WithName(GetName($"jobsearch-batchjobs-{batchJobName.ToLower()}"))
                .WithCleanUp(DoCleanUp)
                .AddLogConfiguration("jobsearch-batchjobrunner")
                .AddBatchjobFeatures()
                .WithNetwork(_network)
                .AddEventBrokerPublisherConfiguration(GetName)
                .WithEnvironment("ConnectionStrings__UserConnectionString",
                    _containerEnvironment.JobSearch.Database!.GetConnectionString(IsLocalHost))
                .WithEnvironment("CorrelationId", correlationId.ToString())
                .WithEntrypoint("dotnet", "Star.JobSearch.Cv.BatchJobRunner.dll", "--name=" + batchJobName)
                .WithEnvironment("BatchLogServiceGateway__CertificateFileName", "/https/clientcert.pfx")
                .WithEnvironment("BatchLogServiceGateway__CertificatePassword", Constants.StarClientCert.Password)
                .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
                .WithEnvironment("BatchLogServiceGateway__EndpointAddress",
                    _containerEnvironment.Dfdg?.ToDockerHttpsEndpoint() + "/BatchLogWCFtService/2/BatchLogService.svc")
                .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
                .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
                .Build();

        _containerEnvironment.JobSearch = _containerEnvironment.JobSearch with
        {
            BatchJobRunner = func
        };
    }

    #endregion

    #region EksternKommunikation

    private void WithEksternKommunikationDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Eksternkommunikation_User", "Eksternkommunikation_User123@"),
        //    DeployCredentials: new("Eksternkommunikation_Deploy", "Eksternkommunikation_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "Eksternkommunikation";

        _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/eksternkommunikation-db:{_containerEnvironment.EksternKommunikation.ImageVersion}",
                databaseName, "Eksternkommunikation.mdf", "Eksternkommunikation_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithEksternKommunikationWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("eksternkommunikation-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/eksternkommunikation-webapi:{_containerEnvironment.EksternKommunikation.ImageVersion}")
            .WithName(GetName("eksternkommunikation-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("eksternkommunikation")
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.EksternKommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();
        _containers.Add(container);

        _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
        {
            WebApi = container
        };
    }

    private void WithEksternkommunikationQueuedMessageDispatchService()
    {
        var cert = ClientCertificateFactory.Create(OrganisationTypeCodeList.STAR);
        var container = new ContainerBuilder()
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.EksternKommunikation.Database)
            .WithImage(
                $"starplatform.azurecr.io/eksternkommunikation-queued-message-dispatch-service:{_containerEnvironment.EksternKommunikation.ImageVersion}")
            .WithName(GetName("eksternkommunikation-queued-message-dispatch-service"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", cert.PasswordClearText)
            .WithResourceMapping(cert.RawData, "/https/clientcert.pfx")
            .WithEnvironment("AppSettings__CallerIdentifier", "CVR:55568510-FID:9200000000964")
            .WithEnvironment("AppSettings__EnvironmentName", "CROSSDOMAINTEST")
            .WithEnvironment("AppSettings__MinimumDurationBetweenBackgroundTaskRunsInSeconds", "10")
            .WithEnvironment("AppSettings__MinimumDurationBetweenMessageDistributionRetriesInSeconds", "10")
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.EksternKommunikation.Database!.GetConnectionString(IsLocalHost))
            //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .Build();
        _containers.Add(container);

        _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
        {
            QueuedMessageDispatchService = container
        };
    }


    private IContainerEnvironmentBuilder WithEksternKommunikationEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
                {
                    BorgerkommunikationEventReceiver = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
                {
                    VisiteringOgStatusEventReceiver = cont
                }
            },
            {
                StarApplication.DFDG,
                cont => _containerEnvironment.EksternKommunikation = _containerEnvironment.EksternKommunikation with
                {
                    DfdgEventReceiver = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/eksternkommunikation-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.EksternKommunikation.ImageVersion}",
                "eksternkommunikation",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.EksternKommunikation.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    private void WithEksternkommunikationFromFoundationEventReceiver()
    {
        var arg = new EventReceiverArgs(
            "foundation",
            $"starplatform.azurecr.io/eksternkommunikation-foundation-eventreceiver:{_containerEnvironment.EksternKommunikation.ImageVersion}",
            "eksternkommunikation",
            "ConnectionStrings__UserConnectionString",
            _containerEnvironment.EksternKommunikation.Database,
            cont => _containerEnvironment.EksternKommunikation =
                _containerEnvironment.EksternKommunikation with { Foundation = cont }
        );
        WithEventReceiver(new[] { arg });
    }

    #endregion

    #region EksterneData

    private void WithEksterneDataDb(bool seedDatabase = true)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "EksterneData";
        _containerEnvironment.EksterneData = _containerEnvironment.EksterneData with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/eksternedata-db:{_containerEnvironment.EksterneData.ImageVersion}",
                databaseName, "EksterneData.mdf", "EksterneData_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);

        if (seedDatabase)
        {
            _databaseSeeds.Add(new DatabaseSeed(_containerEnvironment.EksterneData.Database,
                (x, s) => new EksterneDataStaticTestDataCreatorFactory().Create(x).Create(s)));
        }
    }

    private void WithEksterneDataWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("eksternedata-webapi"));

        var container = new WebApiBuilderSit(port)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .DependsOnExpression(() => _initContainer)
            .WithImage($"starplatform.azurecr.io/eksternedata-webapi:{_containerEnvironment.EksterneData.ImageVersion}")
            .WithName(GetName("eksternedata-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.EksterneData.Database!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.EksterneData = _containerEnvironment.EksterneData with
        {
            WebApi = container
        };
    }

    private void WithEksterneDataEventPublisher()
    {
        BuildBatchJobContainerDelegate func = (batchJobName, correlationId) =>
            new ContainerBuilder()
                .WithDependency(WithRabbitMq, _builtDependencies)
                .DependsOnExpression(() => _containerEnvironment.EksterneData.StagingDatabase)
                .DependsOnExpression(() => _containerEnvironment.EventBroker.RabbitMq)
                .WithImage($"starplatform.azurecr.io/eksternedata-eventpublisher:{_containerEnvironment.EksterneData.ImageVersion}")
                .WithName(GetName($"eksternedata-batchjobs-{batchJobName.ToLower()}"))
                .WithCleanUp(DoCleanUp)
                .AddLogConfiguration("eksternedata-eventpublisher")
                .AddBatchjobFeatures()
                .WithNetwork(_network)
                .AddEventBrokerPublisherConfiguration(GetName)
                .WithEnvironment("BiStaging",
                    _containerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(IsLocalHost))
                .WithEnvironment("ConnectionStrings__BiStaging",
                    _containerEnvironment.EksterneData.StagingDatabase!.GetConnectionString(IsLocalHost))
                .WithEnvironment("CorrelationId", correlationId.ToString())
                .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll")
                .WithCommand("--name=BorgerstamdataOpdateretEventV2")
                .Build();

        _containerEnvironment.EksterneData = _containerEnvironment.EksterneData with
        {
            EventPublisherBatchJob = func
        };
    }

    private void WithStagingDwhDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "Staging_DWH";
        _containerEnvironment.EksterneData = _containerEnvironment.EksterneData with
        {
            StagingDatabase = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };
        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/eksternedata-staging_dwh-db:{_containerEnvironment.EksterneData.ImageVersion}",
                databaseName, "Staging_DWH.mdf", "Staging_DWH_log.ldf", credentialSet);

        _dataFilesList.Add(databaseFiles);
    }

    #endregion

    #region Kontaktforloeb

    private void WithKontaktforloebDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Kontaktforleob_user", "Kontaktforleob_user123@"),
        //    DeployCredentials: new("Kontaktforloeb_Deploy", "Kontaktforloeb_Deploy123@"),
        //    BatchjobCredentials:new("Kontaktforloeb_Batch", "Kontaktforloeb_Batch123@"),
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Kontaktforloeb";
        _containerEnvironment.Kontaktforloeb = _containerEnvironment.Kontaktforloeb with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/kontaktforloeb-db:{_containerEnvironment.Kontaktforloeb.ImageVersion}",
                databaseName, "Kontaktforloeb.mdf", "Kontaktforloeb_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithKontaktforloebWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("kontaktforloeb-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/kontaktforloeb-webapi:{_containerEnvironment.Kontaktforloeb.ImageVersion}")
            .WithName(GetName("kontaktforloeb-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("kontaktforloeb")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Kontaktforloeb.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Kontaktforloeb = _containerEnvironment.Kontaktforloeb with
        {
            WebApi = container
        };
    }

    private IContainerEnvironmentBuilder WithKontaktforloebEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.Kontaktforloeb = _containerEnvironment.Kontaktforloeb with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.Kontaktforloeb = _containerEnvironment.Kontaktforloeb with
                {
                    EventReceiverBorgerkomm = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/kontaktforloeb-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.Kontaktforloeb.ImageVersion}",
                "kontaktforloeb",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.Kontaktforloeb.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region Match

    private void WithMatchDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Match";
        _containerEnvironment.Match = _containerEnvironment.Match with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles($"starplatform.azurecr.io/match-db:{_containerEnvironment.Match.ImageVersion}",
                databaseName, "Match.mdf", "Match_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithKompositDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Komposit";
        _containerEnvironment.Komposit = _containerEnvironment.Komposit with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles($"starplatform.azurecr.io/komposit-db:{_containerEnvironment.Komposit.ImageVersion}",
                databaseName, "Komposit.mdf", "Komposit_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithMatchWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("match-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage($"starplatform.azurecr.io/match-webapi:{_containerEnvironment.Match.ImageVersion}")
            .WithName(GetName("match-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("match")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Match.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Match = _containerEnvironment.Match with
        {
            WebApi = container
        };
    }

    private void WithKompositWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("komposit-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage($"starplatform.azurecr.io/komposit-webapi:{_containerEnvironment.Komposit.ImageVersion}")
            .WithName(GetName("komposit-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("komposit")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.StarClientCert.Password)
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Komposit.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("JobSearch__BaseUrl", "https://" + GetName("jobsearch-webapi"))
            .WithEnvironment("VisiteringOgStatus__BaseUrl", "https://" + GetName("visiteringogstatus-webapi"))
            .WithEnvironment("Kontaktforloeb__BaseUrl", "https://" + GetName("kontaktforloeb-webapi"))
            .WithEnvironment("EksternKommunikation__BaseUrl", "https://" + GetName("eksternkommunikation-webapi"))
            .WithEnvironment("Borgerkommunikation__BaseUrl", "https://" + GetName("borgerkommunikation-webapi"))
            .WithEnvironment("EksterneData__BaseUrl", "https://" + GetName("eksternedata-webapi"))
            .WithEnvironment("Virksomhedsindsats__BaseUrl", "https://" + GetName("virksomhedsindsats-webapi"))
            .WithEnvironment("Ydelsesudstilling__BaseUrl", "https://" + GetName("ydelsesudstilling-webapi"))
            .WithEnvironment("Borgerindsats__BaseUrl", "https://" + GetName("borgerindsats-webapi"))
            .WithEnvironment("Match__BaseUrl", "https://" + GetName("match-webapi"))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithResourceMapping(GetStarCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Komposit = _containerEnvironment.Komposit with
        {
            WebApi = container
        };
    }

    #endregion

    #region Taxonomy Admin

    public IContainerEnvironmentBuilder WithTaxonomyAdminUi()
    {
        var appPort = PortManager.Instance.GetIncrementedWebAppPort(GetName("taxonomyadmin"));
        var bffPort = PortManager.Instance.GetIncrementedWebApiPort(GetName("taxonomyadminbff"));

        var containerUi = new WebAppBuilder()
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.TaxonomyAdmin.BackendForFrontend)
            .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui:{_containerEnvironment.TaxonomyAdmin.ImageVersion}")
            .WithName(GetName("taxonomyadmin"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("NODE_ENV", "production")
            .WithEnvironment("PUBLIC_API_URL",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/bff")
            .WithEnvironment("PUBLIC_LOGIN_URL",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) +
                "/bff/duendebff/login")
            .WithEnvironment("BFF_URL",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort))
            .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
            .WithEnvironment("WATCHPACK_POLLING", "true")
            .WithPortBinding(appPort, 3000)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithResourceMapping(GetJobnetUiSecrets(), "/usr/node/config/secrets.json")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerUi);
        _containerEnvironment.TaxonomyAdmin = _containerEnvironment.TaxonomyAdmin with { WebApp = containerUi };
        return this;
    }

    public IContainerEnvironmentBuilder WithTaxonomyAdminBff()
    {
        var apiPort = PortManager.Instance.GetIncrementedWebApiPort(GetName("taxonomyadminbff"));
        var idsPort = PortManager.Instance.GetIncrementedWebApiPort(GetName("identityserverbackend"));

        var containerBff = new WebApiBuilderSit(apiPort)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.IdentityServer.WebApi)
            .DependsOnExpression(() => _containerEnvironment.Taxonomy.WebApi)
            .DependsOnExpression(() => _containerEnvironment.ApiGateway.WebApi)
            .WithImage(
                $"starplatform.azurecr.io/taxonomy-admin-ui-bff:{_containerEnvironment.TaxonomyAdmin.ImageVersion}")
            .WithName(GetName("taxonomyadminbff"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("taxonomyadminbff")
            .WithEnvironment("UI_URL_BROWSER", "https://taxonomy-admin-ui.star.localhost")
            .WithEnvironment("UI_URL_SERVER", "https://taxonomy-admin-ui.star.localhost:3000")
            .WithEnvironment("OpenIdConnectSettings__Authority", $"{_containerEnvironment.IdentityServer.WebApi!.ToDockerHttpsEndpoint()}")
            .WithEnvironment("OpenIdConnectSettings__ValidIssuer", _containerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(idsPort))
            .WithEnvironment("OpenIdConnectSettings__ClientId", "TaxonomyAdmin")
            .WithEnvironment("OpenIdConnectSettings__ClientSecret", "SecretFromAzureKeyvault")
            .WithEnvironment("TaxonomyAdminBffOptions__IdentityServerBasePath", "/bff/duendebff")
            .WithEnvironment("TaxonomyAdminBffOptions__SessionLifetime", "60")
            .WithEnvironment("TaxonomyAdminBffOptions__TaxonomyServiceUrl", $"{_containerEnvironment.ApiGateway.WebApi!.ToDockerHttpsEndpoint()}")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisHosts", $"{GetName("redis")}:6379")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisPassword", "bffpassword")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisUserName", "taxonomyadminbff")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisPrefix", "taxonomyadminbff")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerBff);
        _containerEnvironment.TaxonomyAdmin =
            _containerEnvironment.TaxonomyAdmin with { BackendForFrontend = containerBff };

        return this;
    }

    #endregion

    #region Taxonomy

    private void WithTaxonomyWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("taxonomy"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithRedis, _builtDependencies)
            .WithDependency(WithFullIam, _builtDependencies)
            .WithImage($"starplatform.azurecr.io/taxonomy:{_containerEnvironment.Taxonomy.ImageVersion}")
            .WithName(GetName("taxonomy"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Taxonomy.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("AppSettings__ConceptUriNameSpace", "http://data.star.dk/esco-star/occupation/")
            .WithEnvironment("IdentityServer__Authority",
                _containerEnvironment.IdentityServer.WebApi!.ToDockerHttpsEndpoint())
            .WithEnvironment("IdentityServer__ValidIssuer",
                $"{_containerEnvironment.IdentityServer.WebApi!.ToDockerHttpsEndpoint()}")
            .WithEnvironment("IdentityServer__Audience", "taxonomy")
            .WithEnvironment("taxonomysecret", SecretTaxo)
            .WithEnvironment("ydelsesudstillingdomainsecret", SecretYdelsesudstilling)
            .WithEnvironment("eksternedatadomainsecret", SecretEksterneData)
            .AddLogConfiguration("taxonomy")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Taxonomy = _containerEnvironment.Taxonomy with { WebApi = container };
    }

    private void WithTaxonomyDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Taxonomy";
        _containerEnvironment.Taxonomy = _containerEnvironment.Taxonomy with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles($"starplatform.azurecr.io/taxonomy-db-thin:latest-stable", databaseName, "Taxonomy.mdf", "Taxonomy_log.ldf", credentialSet);  //BUG: This image does not follow the pattern of the other images, so it is hardcoded here
        //new DatabaseFiles($"starplatform.azurecr.io/taxonomy-db-thin:{_containerEnvironment.Taxonomy.ImageVersion}", databaseName, "Taxonomy.mdf", "Taxonomy_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    #endregion

    #region VirksomhedsIndsats

    private void WithVirksomhedsIndsatsDb(bool seedDatabase = true)
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "VirksomhedsIndsats";
        _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/virksomhedsindsats-db:{_containerEnvironment.VirksomhedsIndsats.ImageVersion}",
                databaseName, "VirksomhedsIndsats.mdf", "VirksomhedsIndsats_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);

        if (seedDatabase)
        {
            _databaseSeeds.Add(new DatabaseSeed(_containerEnvironment.VirksomhedsIndsats.Database,
                (x, s) => new VirksomhedsIndsatsStaticTestDataCreatorFactory().Create(x).Create(s)));
        }
    }

    private void WithVirksomhedsIndsatsWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("virksomhedsindsats-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/virksomhedsindsats-webapi:{_containerEnvironment.VirksomhedsIndsats.ImageVersion}")
            .WithName(GetName("virksomhedsindsats-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("virksomhedsindsats")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.VirksomhedsIndsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
        {
            WebApi = container
        };
    }

    private IContainerEnvironmentBuilder WithVirksomhedsIndsatsEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.EksterneData,
                cont => _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverEksterneData = cont
                }
            },
            {
                StarApplication.Taxonomy,
                cont => _containerEnvironment.VirksomhedsIndsats = _containerEnvironment.VirksomhedsIndsats with
                {
                    EventReceiverTaxonomy = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/virksomhedsindsats-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.VirksomhedsIndsats.ImageVersion}",
                "virksomhedsindsats",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.VirksomhedsIndsats.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region VisiteringOgStatus

    private void WithVisiteringOgStatusDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("VisiteringOgStatus_user", "VisiteringOgStatus_user123@"),
        //    DeployCredentials: new("VisiteringOgStatusn_Deploy", "VisiteringOgStatus_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "VisiteringOgStatus";
        _containerEnvironment.VisiteringOgStatus = _containerEnvironment.VisiteringOgStatus with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/visiteringogstatus-db:{_containerEnvironment.VisiteringOgStatus.ImageVersion}",
                databaseName, "VisiteringOgStatus.mdf", "VisiteringOgStatus_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithVisiteringOgStatusWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("visiteringogstatus-webapi"));

        var container = new WebApiBuilderKyndryl(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithDependency(WithProfileData, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/visiteringogstatus-webapi:{_containerEnvironment.VisiteringOgStatus.ImageVersion}")
            .WithName(GetName("visiteringogstatus-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("visiteringogstatus")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.VisiteringOgStatus.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData",
                _containerEnvironment.ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.VisiteringOgStatus = _containerEnvironment.VisiteringOgStatus with
        {
            WebApi = container
        };
    }

    private IContainerEnvironmentBuilder WithVisiteringOgStatusEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.VisiteringOgStatus = _containerEnvironment.VisiteringOgStatus with
                {
                    EventReceiverBorgerkomm = cont
                }
            },
            {
                StarApplication.DFDG,
                cont => _containerEnvironment.VisiteringOgStatus = _containerEnvironment.VisiteringOgStatus with
                {
                    EventReceiverDFDG = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/visiteringogstatus-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.VisiteringOgStatus.ImageVersion}",
                //ImageName: $"visiteringogstatus-borgerkomm-eventreceiver:latest",
                "visiteringogstatus",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.VisiteringOgStatus.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region Ydelsesudstilling

    private void WithYdelsesudstillingDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Ydelsesudstilling";
        _containerEnvironment.Ydelsesudstilling = _containerEnvironment.Ydelsesudstilling with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/ydelsesudstilling-db:{_containerEnvironment.Ydelsesudstilling.ImageVersion}",
                databaseName, "Ydelsesudstilling.mdf", "Ydelsesudstilling_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
    }

    private void WithYdelsesudstillingWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("ydelsesudstilling-webapi"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => _initContainer)
            .WithDependency(WithRabbitMq, _builtDependencies)
            .WithImage(
                $"starplatform.azurecr.io/ydelsesudstilling-webapi:{_containerEnvironment.Ydelsesudstilling.ImageVersion}")
            .WithName(GetName("ydelsesudstilling-webapi"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("ydelsesudstilling")
            .AddEventBrokerPublisherConfiguration(GetName)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.Ydelsesudstilling.Database!.GetConnectionString(IsLocalHost))
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.Ydelsesudstilling = _containerEnvironment.Ydelsesudstilling with
        {
            WebApi = container
        };
    }

    private IContainerEnvironmentBuilder WithYdelsesudstillingEventReceiver(StarApplication publisherApplication,
        params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.VisiteringOgStatus,
                cont => _containerEnvironment.Ydelsesudstilling = _containerEnvironment.Ydelsesudstilling with
                {
                    EventReceiverVisiteringOgStatus = cont
                }
            },
            {
                StarApplication.Taxonomy,
                cont => _containerEnvironment.Ydelsesudstilling = _containerEnvironment.Ydelsesudstilling with
                {
                    EventReceiverTaxonomy = cont
                }
            },
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.Ydelsesudstilling = _containerEnvironment.Ydelsesudstilling with
                {
                    EventReceiverBorgerkomm = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/ydelsesudstilling-{x.GetValueForDockerImage()}-eventreceiver:{_containerEnvironment.Ydelsesudstilling.ImageVersion}",
                "ydelsesudstilling",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.Ydelsesudstilling.Database,
                map[x]
            ));
        return WithEventReceiver(args);
    }

    #endregion

    #region IdentityServer

    private IContainerEnvironmentBuilder WithIdentityServerWebApi()
    {
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("identityserverbackend"));
        var starLoginPort = PortManager.Instance.GetIncrementedWebAppPort(GetName("star-login-ui"));


        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.IdentityServer.Database)
            .WithImage($"starplatform.azurecr.io/identityserverbackend:{_containerEnvironment.IdentityServer.ImageVersion}")
            .WithName(GetName("identityserverbackend"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration(GetName("identityserverbackend"))
            .WithEnvironment("ConnectionStrings__UserConnectionString", _containerEnvironment.IdentityServer.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__DeployConnectionString", _containerEnvironment.IdentityServer.Database!.GetConnectionString(IsLocalHost)).WithEnvironment("ConnectionStrings__UserConnectionString", _containerEnvironment.IdentityServer.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("IssuerUri", _containerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(port))
            .WithEnvironment("UserAccessRestService__BaseUrl",
                _containerEnvironment.AuthAccessEngine.ToDockerHttpsWebServiceUserEndpoint(
                    GetName("authaccessengine")))
            .WithEnvironment("UserAccessRestService__GetAccessScopesPath", "/accessscopes/{subjectSerialNumber}/{organisationCode}/{organisationType}/{domainName}")
            .WithEnvironment("StarLoginBaseUrl", _containerEnvironment.StarLoginUi.ToDockerExternalHttpsEndpoint(starLoginPort)) // updated variable name to "StarLoginSettings__BaseUrl" in 2024.2
            .WithEnvironment("Idps__testidp__Enable", "true")
            .WithEnvironment("Idps__testidp__Scheme", "testidp")
            .WithEnvironment("Idps__testidp__Name", "OIDC Login")
            .WithEnvironment("Idps__testidp__Authority", "http://testidp.star.localhost")
            .WithEnvironment("Idps__testidp__ValidIssuer", "http://testidp.star.localhost")
            .WithEnvironment("Idps__testidp__ClientId", "IdentityServer")
            .WithEnvironment("Idps__testidp__Secret", "0e159dc2-c774-4888-925f-86e7761e54ac")
            .WithEnvironment("Idps__testidp__Protocol", "http")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.IdentityServer = _containerEnvironment.IdentityServer with { WebApi = container };
        return this;
    }

    private IContainerEnvironmentBuilder WithIdentityServerDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "IdentityServer";
        _containerEnvironment.IdentityServer = _containerEnvironment.IdentityServer with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/identityserver-db-crossdomaintest:{_containerEnvironment.IdentityServer.ImageVersion}",
                databaseName, "IdentityServer.mdf", "IdentityServer_log.ldf", credentialSet);

        _dataFilesList.Add(databaseFiles);
        return this;
    }

    private IContainerEnvironmentBuilder WithIdentityServerDbSeeder()
    {
        var bffPort = PortManager.Instance.GetIncrementedWebApiPort(GetName("taxonomyadminbff"));

        var container = new ContainerBuilder()
            .DependsOnExpression(() => _containerEnvironment.IdentityServer.Database)
            .WithImage($"starplatform.azurecr.io/identityserverseeder:{_containerEnvironment.IdentityServer.ImageVersion}")
            .WithName(GetName($"{GetName("identityserverbackend")}-seeder"))
            .WithEnvironment("ConnectionStrings__UserConnectionString", _containerEnvironment.IdentityServer.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__DeployConnectionString", _containerEnvironment.IdentityServer.Database!.GetConnectionString(IsLocalHost))
            //.WithEnvironment("DomainSecrets__taxonomysecret", SecretTaxo)
            //.WithEnvironment("DomainSecrets__ydelsesudstillingdomainsecret", SecretYdelsesudstilling)
            //.WithEnvironment("DomainSecrets__eksternedatadomainsecret", SecretEksterneData)

            //.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__Secret", "SecretFromAzureKeyvault")
            //.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__RedirectUri", https://taxonomyadmin-t12.star.localhost/bff/signin-oidc)
            //.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__PostLogoutRedirectUri", https://taxonomyadmin-t12.star.localhost/bff/signout-callback-oidc)
            //.WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__BackChannelLogoutUri", https://taxonomyadmin-t12.star.localhost/bff/duendebff/backchannel)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__Taxonomy__Secret", SecretTaxo)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__Ydelsesudstilling__Secret", SecretYdelsesudstilling)
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__EksterneData__Secret", SecretEksterneData)

            .WithEnvironment("IdentityStoreOptions__UpdateIdentityServerConfiguration", "true")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__RedirectUri",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/bff/signin-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__PostLogoutRedirectUri",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/signout-callback-oidc")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__TaxonomyAdmin__BackChannelLogoutUri",
                _containerEnvironment.TaxonomyAdmin.ToDockerExternalHttpsEndpoint(bffPort) + "/duendebff/backchannel")
            .WithEnvironment("IdentityStoreOptions__IdentityServerClientSettings__Taxonomy__Secret", SecretTaxo)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .Build();

        _containers.Add(container);
        return this;
    }

    #endregion

    #region StarLoginCertificateOIDC

    public IContainerEnvironmentBuilder WithStarLoginUI()
    {
        var port = PortManager.Instance.GetIncrementedWebAppPort(GetName("star-login-ui"));
        var idsPort = PortManager.Instance.GetIncrementedWebApiPort(GetName("identityserverbackend"));
        var starloginUiContainer = new WebAppBuilder()
            .DependsOnExpression(() => _initContainer)
            .WithImage($"starplatform.azurecr.io/starlogin-ui:{_containerEnvironment.StarLoginUi.ImageVersion}")
            .WithName(GetName("star-login-ui"))
            .WithEnvironment("NODE_ENV", "production")
            .WithEnvironment("PUBLIC_BFF_API_URL", _containerEnvironment.StarLoginUi.ToDockerExternalHttpsEndpoint(port))
            .WithEnvironment("PUBLIC_IDS_API_URL", _containerEnvironment.IdentityServer.ToDockerExternalHttpEndpoint(idsPort)) //"https://star.localhost:6001")
            .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
            .WithPortBinding(port, 3000)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .Build();
        _containers.Add(starloginUiContainer);

        _containerEnvironment.StarLoginUi = _containerEnvironment.StarLoginUi with { WebApp = starloginUiContainer };
        return this;
    }

    // Todo: Replace with TestIdp

    //private void WithStarLoginCertificateOidcDb()
    //{
    //    UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

    //    const string databaseName = "StarloginCertificate";
    //    _containerEnvironment.StarLoginCertificateOidc = _containerEnvironment.StarLoginCertificateOidc with
    //    {
    //        Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
    //    };

    //    var databaseFiles =
    //        new DatabaseFiles(
    //            $"starplatform.azurecr.io/certificatelogin-db:{_containerEnvironment.StarLoginCertificateOidc.ImageVersion}",
    //            databaseName, "StarloginCertificate.mdf", "StarloginCertificate_log.ldf", credentialSet);

    //    _dataFilesList.Add(databaseFiles);
    //}

    //private void WithStarLoginCertificateOidc()
    //{
    //    var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("starlogincertificate"));

    //    var container = new WebApiBuilder()
    //        .DependsOnExpression(() => _initContainer)
    //        .DependsOnExpression(() => _containerEnvironment.StarLoginCertificateOidc.Database)
    //        .WithImage(
    //            $"starplatform.azurecr.io/starlogincertificate:{_containerEnvironment.StarLoginCertificateOidc.ImageVersion}")
    //        .WithName(GetName("starlogincertificate"))
    //        .WithCleanUp(DoCleanUp)
    //        .WithNetwork(_network)
    //        .AddLogConfiguration("starlogincertificate")
    //        .WithEnvironment("USE_SSL", "true")
    //        .WithEnvironment("ProviderOptions__ConnectionString",
    //            _containerEnvironment.StarLoginCertificateOidc.Database!.GetConnectionString(IsLocalHost))
    //        .WithEnvironment("ProviderOptions__IssuerUri",
    //            $"https://{_containerEnvironment.GetEnvironmentCode()}-certificate.star.localhost/") // starlocalhost med egen port
    //        .WithEnvironment("ProviderOptions__KeysDirectory", "/app/keys")
    //        .WithEnvironment("ProviderOptions__CertificateForwardingHeader", "X-Forwarded-Tls-Client-Cert")
    //        .WithEnvironment("ProviderOptions__AllowedCertificateAuthorities",
    //            "DC=int, CN=STARDFDG-CA, DC=startest, DC=dk;C=DK, O=Den Danske Stat, OU=Test - cti, CN=Den Danske Stat OCES rod-CA;C=DK, O=Den Danske Stat, OU=Test - cti, CN=Den Danske Stat OCES udstedende-CA 1")
    //        .WithEnvironment("ProviderOptions__IdentityServerClientId", "IdentityServer")
    //        .WithEnvironment("ProviderOptions__IdentityServerSecret", Secret)
    //        .WithEnvironment("ProviderOptions__IdentityServerRedirectUri",
    //            "https://login.star.localhost/certificate/signin-oidc") //ekstern til ids
    //        .WithEnvironment("ProviderOptions__IdentityServerPostLogoutRedirectUri",
    //            "https://login.star.localhost/certificate/signout-callback-oidc") //ekstern til ids
    //        .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
    //        .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
    //        .WithEnvironment("FeatureManagement__DisableAllRevocationChecks", "false")
    //        
    //        .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
    //        .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
    //        .Build();
    //    _containers.Add(container);
    //    _containerEnvironment.StarLoginCertificateOidc = _containerEnvironment.StarLoginCertificateOidc with { WebApi = container };
    //}

    #endregion

    #region Medlemskabstilknytning

    private IContainerEnvironmentBuilder WithMedlemskabstilknytningDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "MedlemskabstilknytningDb";
        _containerEnvironment.Medlemskabstilknytning = _containerEnvironment.Medlemskabstilknytning with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/medlemskabstilknytning-db-thin:{_containerEnvironment.AuthAccessEngine.ImageVersion}",
                databaseName, "MedlemskabsTilknytningDb.mdf", "MedlemskabsTilknytningDb_log.ldf", credentialSet);

        _dataFilesList.Add(databaseFiles);
        return this;
    }

    private IContainerEnvironmentBuilder WithMedlemskabstilknytningEventReceiver(StarApplication publisherApplication, params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.Borgerkommunikation,
                cont => _containerEnvironment.Medlemskabstilknytning = _containerEnvironment.Medlemskabstilknytning with
                {
                    BorgerKommunikationEventReceiver = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/medlemskabstilknytning-eventreceiver:{_containerEnvironment.Medlemskabstilknytning.ImageVersion}",
                "medlemskabstilknytning",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.Medlemskabstilknytning.Database,
                map[x], new Dictionary<string, string>()
                {
                    {"AppSettings__CallerIdentifier", "NOT_USED"}
                }
            ));
        return WithEventReceiver(args);
    }

    private IContainerEnvironmentBuilder WithMedlemskabstilknytningWebApi()
    {
        var authorityUrl = _containerEnvironment.IdentityServer.ToDockerHttpEndpoint(GetName("medlemskabstilknytning"));
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("medlemskabstilknytning"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.Medlemskabstilknytning.Database)
            .WithImage($"starplatform.azurecr.io/medlemskabstilknytning:{_containerEnvironment.AuthAccessEngine.ImageVersion}")
            .WithName(GetName("medlemskabstilknytning"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionStrings__UserConnectionString", _containerEnvironment.Medlemskabstilknytning.Database!.GetConnectionString(IsLocalHost))
            //.WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            //.WithEnvironment("IdentityServer__Audience", "authaccessengine")
            //.WithEnvironment("IdentityServer__Authority", authorityUrl)
            //.WithEnvironment("IdentityServer__ValidIssuer", authorityUrl)
            //.WithEnvironment("AppSettings__JwtTokenValidationDisabled", "false")
            //.WithEnvironment("ErrorHandling__ShowDetailsForUnhandledExceptions", "true")
            //.WithEnvironment("RedisOptions__RedisHosts", $"{GetName("redis")}:6379")
            //.WithEnvironment("RedisOptions__RedisPassword", "authaccessenginepassword")
            //.WithEnvironment("RedisOptions__RedisUserName", "authaccessengine")
            //.WithEnvironment("RedisOptions__RedisPrefix", "authaccessengine")
            .WithEnvironment("FeatureManagement__EnableMedlemskabstilknytningsService", "false")
            .AddLogConfiguration("medlemskabstilknytning")

            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.AuthAccessEngine = _containerEnvironment.AuthAccessEngine with
        {
            WebApi = container
        };
        return this;
    }
    #endregion

    #region AuthAccess

    private IContainerEnvironmentBuilder WithAuthAccessDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "AuthAccessEngineDb";
        _containerEnvironment.AuthAccessEngine = _containerEnvironment.AuthAccessEngine with
        {
            Database = new DatabaseContext(_containerEnvironment.DatabaseServer, databaseName, credentialSet)
        };

        var databaseFiles =
            new DatabaseFiles(
                $"starplatform.azurecr.io/authaccess-db-thin:{_containerEnvironment.AuthAccessEngine.ImageVersion}",
                databaseName, "AuthAccessEngineDb.mdf", "AuthAccessEngineDb_log.ldf", credentialSet);

        _dataFilesList.Add(databaseFiles);
        return this;
    }

    private IContainerEnvironmentBuilder WithAuthAccessEngineEventReceiver(StarApplication publisherApplication, params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            {
                StarApplication.EksternKommunikation,
                cont => _containerEnvironment.AuthAccessEngine = _containerEnvironment.AuthAccessEngine with
                {
                    EksternKommEventReceiver = cont
                }
            }
        };

        var args = Concat(publisherApplication, publisherApplications).Where(map.ContainsKey).Select(x =>
            new EventReceiverArgs(
                x.GetValueForDockerImage(),
                $"starplatform.azurecr.io/authaccessengine-eksternkomm-eventreceiver:{_containerEnvironment.AuthAccessEngine.ImageVersion}",
                "authaccessengine",
                "ConnectionStrings__UserConnectionString",
                _containerEnvironment.AuthAccessEngine.Database,
                map[x], new Dictionary<string, string>()
                {
                    {"AppSettings__CallerIdentifier", "NOT_USED"}
                }
            ));
        return WithEventReceiver(args);
    }


    private IContainerEnvironmentBuilder WithAuthAccessWebApi()
    {
        var authorityUrl =
            _containerEnvironment.IdentityServer.ToDockerHttpEndpoint(
                GetName("identityserverbackend"));
        var port = PortManager.Instance.GetIncrementedWebApiPort(GetName("authaccessengine"));

        var container = new WebApiBuilderSit(port)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.IdentityServer.WebApi)
            .DependsOnExpression(() => _containerEnvironment.AuthAccessEngine.Database)
            .WithImage($"starplatform.azurecr.io/authaccessengine:{_containerEnvironment.AuthAccessEngine.ImageVersion}")
            .WithName(GetName("authaccessengine"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionStrings__UserConnectionString",
                _containerEnvironment.AuthAccessEngine.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .WithEnvironment("IdentityServer__Audience", "authaccessengine")
            .WithEnvironment("IdentityServer__Authority", authorityUrl)
            .WithEnvironment("IdentityServer__ValidIssuer", authorityUrl)
            .WithEnvironment("AppSettings__JwtTokenValidationDisabled", "false")
            .WithEnvironment("ErrorHandling__ShowDetailsForUnhandledExceptions", "true")
            .WithEnvironment("RedisOptions__RedisHosts", $"{GetName("redis")}:6379")
            .WithEnvironment("RedisOptions__RedisPassword", "authaccessenginepassword")
            .WithEnvironment("RedisOptions__RedisUserName", "authaccessengine")
            .WithEnvironment("RedisOptions__RedisPrefix", "authaccessengine")
            .AddLogConfiguration("authaccess")

            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(container);
        _containerEnvironment.AuthAccessEngine = _containerEnvironment.AuthAccessEngine with
        {
            WebApi = container
        };
        return this;
    }

    #endregion

    #region Jobnet

    public IContainerEnvironmentBuilder WithJobnet()
    {
        AddBorgerCms();
        AddJobnetBff();
        AddJobnetUi();
        return this;
    }

    private void AddJobnetUi()
    {
        var appPort = PortManager.Instance.GetIncrementedWebAppPort(GetName("jobnet-ui"));
        var containerUi = new WebAppBuilder()
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.JobnetApp.BackendForFrontend)
            .WithImage($"starplatform.azurecr.io/jobnet-ui:{_containerEnvironment.JobnetApp.ImageVersion}")
            .WithName(GetName("jobnet-ui"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            //.WithEnvironment("NODE_EXTRA_CA_CERTS", "/etc/ssl/certs/local-ca.crt")
            .WithEnvironment("PUBLIC_BFF_URL", $"https://star.localhost:{appPort}/bff")
            .WithEnvironment("BFF_URL",
                $"{_containerEnvironment.JobnetApp.BackendForFrontend!.ToDockerHttpsEndpoint()}")
            .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
            //.WithEnvironment("HTTPS_PFX_PASSPHRASE", Constants.LocalPfxPassword)
            .WithPortBinding(appPort, 3000)
            .WithResourceMapping(GetJobnetUiSecrets(), "/usr/node/config/secrets.json")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerUi);
        _containerEnvironment.JobnetApp = _containerEnvironment.JobnetApp with
        {
            WebApp = containerUi
        };
    }

    private void AddJobnetBff()
    {
        var baseName = "jobnet-bff";

        var uiAppPort = PortManager.Instance.GetIncrementedWebAppPort(GetName("jobnet-ui"));
        var apiPort = PortManager.Instance.GetIncrementedWebApiPort(GetName(baseName));
        var containerBff = new WebApiBuilderSit(apiPort)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => _containerEnvironment.JobnetApp.Cms!.WebApp)
            .DependsOnExpression(() => _containerEnvironment.JobnetApp.Cms!.Database)
            //.DependsOnExpression(() => ApiGateway)_containerEnvironment.
            .WithImage($"starplatform.azurecr.io/jobnet-bff:{_containerEnvironment.JobnetApp.ImageVersion}")
            .WithName(GetName(baseName))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration(baseName)
            //Latest environment variables are defined here: https://dev.azure.com/STARPLATFORM/STAR/_git/jobnet?path=/development/docker/docker-compose.env.yml
            .WithEnvironment("UI_URL_BROWSER", $"{GetName("jobnet-ui")}")
            .WithEnvironment("UI_URL_SERVER", $"https://{GetName("jobnet-ui")}:{uiAppPort}")
            .WithEnvironment("CMS__URL", $"{_containerEnvironment.JobnetApp.Cms.WebApp.ToDockerExternalHttpsEndpoint()}")
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerBff);
        _containerEnvironment.JobnetApp = _containerEnvironment.JobnetApp with
        {
            BackendForFrontend = containerBff
        };
    }

    private void AddBorgerCms()
    {
        var conStr =
            _containerEnvironment.DatabaseServer.GetConnectionString("umbracoDb", IsLocalHost,
                MsSqlBuilder.SaCredentials);

        var cmsPort = PortManager.Instance.GetIncrementedWebAppPort(GetName("borger-cms"));
        var containerCms = new WebAppBuilder()
            .DependsOnExpression(() => _initContainer)
            .WithImage(
                $"starplatform.azurecr.io/borger-cms:{_containerEnvironment.JobnetApp.ImageVersion}") //let's use the same image tag as jobnet even though borger-cms and jobnet are not in the same repository
            .WithName(GetName("borger-cms"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("borger-cms")
            .WithEnvironment("USE_SSL", "true")
            .WithEnvironment("ConnectionStrings__umbracoDbDSN", conStr)
            .WithEnvironment("ConnectionStrings__umbracoDbDSN_ProviderName", "Microsoft.Data.SqlClient")
            .WithPortBinding(cmsPort, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerCms);
        _containerEnvironment.JobnetApp = _containerEnvironment.JobnetApp with
        {
            Cms = new CmsEnvironment(containerCms,
                _containers.OfType<MsSqlContainer>()
                    .Single()) //this odd construction is caused by Umbraco which has a different setup than other STAR components
        };
    }

    #endregion
}

public record RabbitUser(UsernamePassword Credentials, string Tags, string Configure, string Read, string Write);

public record EventReceiverArgs(
    string Name,
    string ImageName,
    string NameSeedPrefix,
    string ConnectionStringConfigurationName,
    DatabaseContext? DatabaseContext,
    Action<EventReceiverContainer>? InitializationAction, IDictionary<string, string>? AdditionalEnvironmentVariables = null);

public record DatabaseContext(DatabaseServer Server, string DatabaseName, UsernamePasswordSet Credentials);

public record DatabaseServer(MsSqlContainer Container, int ExternalPort, string ContainerName);

public record DatabaseFiles(
    string ImageName,
    string DatabaseName,
    string DataFile,
    string LogFile,
    UsernamePasswordSet Credentials)
{
    public string GetCreateDatabaseScript(string datafile, string logfile)
    {
        return $"""
                CREATE DATABASE [{DatabaseName}]
                ON ( FILENAME = '/var/opt/mssql/data/{datafile}' )
                LOG ON ( FILENAME = '/var/opt/mssql/data/{logfile}' )
                FOR ATTACH;
                """;
    }
}

public record DatabaseSeed(DatabaseContext Database, Func<string, ISecurityContext, Task> InsertData);