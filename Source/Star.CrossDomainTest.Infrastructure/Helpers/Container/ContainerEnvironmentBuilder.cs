using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilderStep, IContainerEnvironmentBuilder, IAsyncDisposable
{
    public DockerMockedServer<DawaMockServerEndpoint>? Dawa { get; private set; }
    public IList<DockerMockedServer<WebHookMockServerEndpoint>> Webhooks { get; } = new List<DockerMockedServer<WebHookMockServerEndpoint>>();
    public DockerMockedServer<DfdgMockServerEndpoint>? Dfdg { get; private set; }
    public DockerMockedServer<JobnetMockServerEndpoint>? JobnetData { get; private set; }
    public DockerMockedServer<LegacyMockServerEndpoint>? Legacy { get; private set; }
    public DockerMockedServer<AnkiroManagementMockServerEndpoint>? AnkiroManagement { get; private set; }
    public DockerMockedServer<AnkiroSearchMockServerEndpoint>? AnkiroSearch { get; private set; }
    public JobSearchEnvironment JobSearch { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public EksterneDataEnvironment EksterneData { get; private set; } = new("latest-stable", null, null, null, null);
    public EksternKommunikationEnvironment EksternKommunikation { get; private set; } = new("latest-stable", null, null, null, null, null, null, null, null);
    public BorgerkommunikationEnvironment Borgerkommunikation { get; private set; } = new("latest-stable", null, null, null, null, null);
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; private set; } = new("latest-stable", null, null, null, null, null);
    public KontaktforloebEnvironment Kontaktforloeb { get; private set; } = new("latest-stable", null, null, null, null, null);
    public BorgerindsatsEnvironment Borgerindsats { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public MatchEnvironment Match { get; private set; } = new("latest-stable", null, null);
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public WebAppContainer? Lss { get; private set; }
    public JobnetEnvironment JobnetApp { get; private set; } = new("latest-stable-2024.2", null, null, null);
    public TaxonomyEnvironment Taxonomy { get; private set; } = new("212", null, null);
    public TaxonomyAdminEnvironment TaxonomyAdmin { get; private set; } = new("latest-stable-2023.4", null, null);
    public IdentityServerEnvironment IdentityServer { get; private set; } = new("2023.4.8", null, null);
    public AuthAccessEnvironment AuthAccess { get; private set; } = new("2023.4.20", null, null);
    public WebApiContainer? ApiGateway { get; private set; }
    public IContainer? RabbitMqContainer { get; private set; }
    public DatabaseContext? ProfileDataDb { get; private set; }
    public DatabaseContext? BrokerServicesDb { get; private set; }
    private readonly DatabaseServer _databaseServer;

    private bool _disposed;
    private IContainer? _initContainer;
    private readonly string _randomSeed;
    private readonly INetwork _network;
    private bool _networkCreated;
    private readonly IVolume _sslTrustStore;
    private bool _sslTrustStoreCreated;
    private readonly List<IContainer> _containers = new();
    public IReadOnlyCollection<IContainer> Containers => _containers;
    private readonly IList<DatabaseFiles> _dataFilesList = new List<DatabaseFiles>();

    private const bool IsLocalHost = false;
    private const bool DoCleanUp = true;

    //below fields are static to ensure that port numbers are calculated across all parallel running tests (==> expect no port collision)
    private static int _wireMockPortCounter = 6000;
    private static int _sqlPortCounter = 1434;
    private static int _webApiPortCounter = 5000;
    private static int _webAppPortCounter = 7000;
    private static int _rabbitMqGuiPortCounter = 15673;
    private static int _rabbitMqServerPortCounter = 5673;

    internal ContainerEnvironmentBuilder()
    {
        _randomSeed = GenerateRandomSeed() + "-";
        _network = new NetworkBuilder()
            .WithDriver(NetworkDriver.Bridge)
            .WithName(_randomSeed + "cross-domain-test-network")
            .Build();

        _sslTrustStore = new VolumeBuilder()
            .WithName(_randomSeed + "cross-domain-test-ssl-trust-store")
            .Build();

        StarLogger.Instance.MinLogLevel = LogLevel.Warning;
        TestcontainersSettings.Logger = StarLogger.Instance;

        WithInit();

        int port = _sqlPortCounter;
        Increment(ref _sqlPortCounter);
        string sqlServerContainerName = GetNameSeed("sql-server.star.localhost");
        MsSqlContainer sqlContainer = WithSqlServer(port, sqlServerContainerName);
        _databaseServer = new DatabaseServer(sqlContainer, port, sqlServerContainerName);
    }

    public IEnumerable<IBusinessDomainEnvironment> GetEnvironments()
    {
        yield return Borgerindsats;
        yield return Borgerkommunikation;
        yield return EksterneData;
        yield return EksternKommunikation;
        yield return JobSearch;
        yield return Kontaktforloeb;
        yield return Taxonomy;
        yield return VirksomhedsIndsats;
        yield return VisiteringOgStatus;
        yield return Ydelsesudstilling;
        yield return Match;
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

    public IContainerEnvironmentBuilderStep WithProfileData()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials);
        ProfileDataDb = new DatabaseContext(_databaseServer, "ProfileData", credentialSet);
        BrokerServicesDb = new DatabaseContext(_databaseServer, "BrokerServices", credentialSet);
        DatabaseFiles databaseFiles1 = new DatabaseFiles("starplatform.azurecr.io/profiledata-db:latest-stable", "BrokerServices", "BrokerServices.mdf", "BrokerServices_log.ldf", credentialSet);
        DatabaseFiles databaseFiles2 = new DatabaseFiles("starplatform.azurecr.io/profiledata-db:latest-stable", "ProfileData", "ProfileData.mdf", "ProfileData_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles1);
        _dataFilesList.Add(databaseFiles2);
        return this;
    }

    private void WithInit()
    {
        _initContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp3")
            .WithName(GetNameSeed("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        _containers.Add(_initContainer);
    }

    #region Borgerindsats
    public IContainerEnvironmentBuilderStep WithBorgerindsatsDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Borgerindsats";
        Borgerindsats = Borgerindsats with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/borgerindsats-db:{Borgerindsats.ImageVersion}", databaseName, "Borgerindsats.mdf", "Borgerindsats_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerindsatsWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/borgerindsats-webapi:{Borgerindsats.ImageVersion}")
            .WithName(GetNameSeed("borgerindsats-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("borgerindsats")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", Borgerindsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Borgerindsats.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        Borgerindsats = Borgerindsats with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerindsatsEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.Borgerkommunikation, (cont) => Borgerindsats = Borgerindsats with { EventReceiverBorgerkomm = cont } },
            { StarApplication.EksterneData, (cont) => Borgerindsats = Borgerindsats with { EventReceiverEksterneData = cont } },
            { StarApplication.Kontaktforloeb, (cont) => Borgerindsats = Borgerindsats with { EventReceiverKontaktforloeb = cont} },
            { StarApplication.VisiteringOgStatus, (cont) => Borgerindsats = Borgerindsats with { EventReceiverVisiteringOgStatus = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/borgerindsats-{x.GetValueForDockerImage()}-eventreceiver:{Borgerindsats.ImageVersion}",
            NameSeedPrefix: "borgerindsats",
            ConnectionStringConfigurationName: "ConnectionStrings__UserConnectionString",
            DatabaseContext: Borgerindsats.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region Borgerkommunikation
    public IContainerEnvironmentBuilderStep WithBorgerkommunikationDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Borgerkommunikation_User", "Borgerkommunikation_User123@"),
        //    DeployCredentials: new("Borgerkommunikation_Deploy", "Borgerkommunikation_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Borgerkommunikation";
        Borgerkommunikation = Borgerkommunikation with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/borgerkommunikation-db:{Borgerkommunikation.ImageVersion}", databaseName, "BorgerKommunikation.mdf", "BorgerKommunikation_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerkommunikationWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/borgerkommunikation-webapi:{Borgerkommunikation.ImageVersion}")
            //.WithImage($"borgerkommunikation-webapi:latest") //til test lokalt
            .WithName(GetNameSeed("borgerkommunikation-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("borgerkommunikation")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("BorgerkommunikationUserConnectionString", Borgerkommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Borgerkommunikation.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        Borgerkommunikation = Borgerkommunikation with
        {
            WebApi = container
        };

        return this;
    }


    public IContainerEnvironmentBuilderStep WithBorgerkommunikationEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.EksterneData, (cont) => Borgerkommunikation = Borgerkommunikation with { EventReceiverEksterneData = cont } },
            { StarApplication.VisiteringOgStatus, (cont) => Borgerkommunikation = Borgerkommunikation with { EventReceiverVisiteringOgStatus = cont } },
            { StarApplication.Borgerindsats, (cont) => Borgerkommunikation = Borgerkommunikation with { EventReceiverBorgerindsats = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/borgerkomm-{x.GetValueForDockerImage()}-eventreceiver:{Borgerkommunikation.ImageVersion}",
            //ImageName: $"borgerkomm-{x.GetValueForDockerImage()}-eventreceiver:latest",
            NameSeedPrefix: "borgerkomm",
            ConnectionStringConfigurationName: "ConnectionStrings__BorgerkommunikationUserConnectionString",
            DatabaseContext: Borgerkommunikation.Database,
            InitializationAction: map[x]
            ));
        return WithEventReceiver(args);
    }
    #endregion

    #region JobSearch
    public IContainerEnvironmentBuilderStep WithJobSearchDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("JobSearch_user", "JobSearch_user123@"),
        //    DeployCredentials: new("JobSearch_Deploy", "JobSearch_Deploy123@"),
        //    BatchjobCredentials: new("Jobsearch_Batch", "Jobsearch_Batch123@")); //This user is likely not used in prod
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "JobSearch";
        JobSearch = JobSearch with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };
        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/jobsearch-db:{JobSearch.ImageVersion}", databaseName, "JobSearch.mdf", "JobSearch_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{JobSearch.ImageVersion}")
            //.WithImage($"jobsearch-webapi:latest")
            .WithName(GetNameSeed("jobsearch-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("jobsearch")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("JobSearchUserConnectionString", JobSearch.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => JobSearch.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        JobSearch = JobSearch with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            //StarApplication.EksterneData is temp unused qua DS-13378 { StarApplication.EksterneData, (cont) => JobSearch = JobSearch with { EksterneDataEventReceiver = cont } },
            { StarApplication.Borgerindsats, (cont) => JobSearch = JobSearch with { BorgerIndsatsEventReceiver = cont } },
            { StarApplication.Borgerkommunikation, (cont) => JobSearch = JobSearch with { BorgerKommunikationEventReceiver = cont } },
            { StarApplication.Taxonomy, (cont) => JobSearch = JobSearch with { TaxonomyEventReceiver = cont } },
            { StarApplication.VisiteringOgStatus, (cont) => JobSearch = JobSearch with { VisiteringOgStatusEventReceiver = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/jobsearch-{x.GetValueForDockerImage()}-eventreceiver:{JobSearch.ImageVersion}",
            //ImageName: $"jobsearch-{x.GetValueForDockerImage()}-eventreceiver:latest",
            NameSeedPrefix: "jobsearch",
            ConnectionStringConfigurationName: "ConnectionStrings__JobSearchUserConnectionString",
            DatabaseContext: JobSearch.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region EksternKommunikation
    public IContainerEnvironmentBuilderStep WithEksternkommunikationDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Eksternkommunikation_User", "Eksternkommunikation_User123@"),
        //    DeployCredentials: new("Eksternkommunikation_Deploy", "Eksternkommunikation_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "Eksternkommunikation";

        EksternKommunikation = EksternKommunikation with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/eksternkommunikation-db:{EksternKommunikation.ImageVersion}", databaseName, "Eksternkommunikation.mdf", "Eksternkommunikation_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternkommunikationWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);
        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-webapi:{EksternKommunikation.ImageVersion}")
            .WithName(GetNameSeed("eksternkommunikation-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("eksternkommunikation")
            .WithEnvironment("UserConnectionString", EksternKommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => EksternKommunikation.Database)
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternkommunikationQueuedMessageDispatchService()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-queued-message-dispatch-service:{EksternKommunikation.ImageVersion}")
            .WithName(GetNameSeed("eksternkommunikation-queued-message-dispatch-service.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("AppSettings__CallerIdentifier", "CVR:55568510-FID:9200000000964")
            .WithEnvironment("AppSettings__EnvironmentName", "CROSSDOMAINTEST")
            .WithEnvironment("AppSettings__MinimumDurationBetweenBackgroundTaskRunsInSeconds", "10")
            .WithEnvironment("AppSettings__MinimumDurationBetweenMessageDistributionRetriesInSeconds", "10")
            .WithEnvironment("ConnectionStrings__UserConnectionString", EksternKommunikation.Database!.GetConnectionString(IsLocalHost))
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => EksternKommunikation.Database)
            //.WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation with
        {
            QueuedMessageDispatchService = container
        };

        return this;
    }


    public IContainerEnvironmentBuilderStep WithEksternkommunikationEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.Borgerkommunikation, (cont) => EksternKommunikation = EksternKommunikation with { BorgerkommunikationEventReceiver = cont } },
            { StarApplication.EksterneData, (cont) => EksternKommunikation = EksternKommunikation with { EksterneDataEventReceiver = cont } },
            { StarApplication.VisiteringOgStatus, (cont) => EksternKommunikation = EksternKommunikation with { VisiteringOgStatusEventReceiver = cont } },
            { StarApplication.DFDG, (cont) => EksternKommunikation = EksternKommunikation with { DfdgEventReceiver = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/eksternkommunikation-{x.GetValueForDockerImage()}-eventreceiver:{EksternKommunikation.ImageVersion}",
            NameSeedPrefix: "eksternkommunikation",
            ConnectionStringConfigurationName: "ConnectionStrings__UserConnectionString",
            DatabaseContext: EksternKommunikation.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }

    public IContainerEnvironmentBuilderStep WithEksternkommunikationFromFoundationEventReceiver()
    {
        var arg = new EventReceiverArgs(
            Name: "foundation",
            ImageName: $"starplatform.azurecr.io/eksternkommunikation-foundation-eventreceiver:{EksternKommunikation.ImageVersion}",
            NameSeedPrefix: "eksternkommunikation",
            ConnectionStringConfigurationName: "ConnectionStrings__UserConnectionString",
            DatabaseContext: EksternKommunikation.Database,
            InitializationAction: (cont) => EksternKommunikation = EksternKommunikation with { Foundation = cont }
        );
        return WithEventReceiver(new[] { arg });
    }
    #endregion

    #region EksterneData

    public IContainerEnvironmentBuilderStep WithEksterneDataDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "EksterneData";
        EksterneData = EksterneData with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/eksternedata-db:{EksterneData.ImageVersion}", databaseName, "EksterneData.mdf", "EksterneData_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksterneDataWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/eksternedata-webapi:{EksterneData.ImageVersion}")
            //.WithImage($"eksternedata-webapi:latest") //til test lokalt
            .WithName(GetNameSeed("eksternedata-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("EksterneDataUserConnectionString", EksterneData.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => EksterneData.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        EksterneData = EksterneData with
        {
            WebApi = container
        };

        return this;
    }

    public IContainer WithEksterneDataEventPublisher(IBatchJob batchJob, Guid correlationId)
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternedata-eventpublisher:{EksterneData.ImageVersion}")
            .WithName(GetNameSeed($"{batchJob.Name}-eksternedata-eventpublisher.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("BiStaging", EksterneData.StagingDatabase!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__BiStaging", EksterneData.StagingDatabase!.GetConnectionString(IsLocalHost))
            .WithEnvironment("CorrelationId", correlationId.ToString()) //TODO: verify if this CorrelationId still is required
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .DependsOnExpression(() => EksterneData.StagingDatabase)
            .DependsOnExpression(() => RabbitMqContainer)
            .Build();

        EksterneData = EksterneData with
        {
            EventPublisherBatchJob = container
        };

        return container;
    }

    public IContainerEnvironmentBuilderStep WithStagingDwh()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);
        const string databaseName = "Staging_DWH";
        EksterneData = EksterneData with
        {
            StagingDatabase = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };
        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/staging_dwh-db:{EksterneData.ImageVersion}", databaseName, "Staging_DWH.mdf", "Staging_DWH_log.ldf", credentialSet);

        _dataFilesList.Add(databaseFiles);
        return this;
    }
    #endregion

    #region Kontaktforloeb
    public IContainerEnvironmentBuilderStep WithKontaktforloebDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("Kontaktforleob_user", "Kontaktforleob_user123@"),
        //    DeployCredentials: new("Kontaktforloeb_Deploy", "Kontaktforloeb_Deploy123@"),
        //    BatchjobCredentials:new("Kontaktforloeb_Batch", "Kontaktforloeb_Batch123@"),
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Kontaktforloeb";
        Kontaktforloeb = Kontaktforloeb with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/kontaktforloeb-db:{Kontaktforloeb.ImageVersion}", databaseName, "Kontaktforloeb.mdf", "Kontaktforloeb_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithKontaktforloebWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/kontaktforloeb-webapi:{Kontaktforloeb.ImageVersion}")
            .WithName(GetNameSeed("kontaktforloeb-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("kontaktforloeb")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("KontaktforloebUserConnectionString", Kontaktforloeb.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Kontaktforloeb.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        Kontaktforloeb = Kontaktforloeb with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithKontaktforloebEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.VisiteringOgStatus, (cont) => Kontaktforloeb = Kontaktforloeb with { EventReceiverVisiteringOgStatus = cont } },
            { StarApplication.Borgerkommunikation, (cont) => Kontaktforloeb = Kontaktforloeb with { EventReceiverBorgerkomm = cont } },
            { StarApplication.EksterneData, (cont) => Kontaktforloeb = Kontaktforloeb with { EventReceiverEksterneData = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/kontaktforloeb-{x.GetValueForDockerImage()}-eventreceiver:{Kontaktforloeb.ImageVersion}",
            NameSeedPrefix: "kontaktforloeb",
            ConnectionStringConfigurationName: "ConnectionStrings__KontaktforloebUserConnectionString",
            DatabaseContext: Kontaktforloeb.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region Match
    public IContainerEnvironmentBuilderStep WithMatchDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Match";
        Match = Match with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/match-db:{Match.ImageVersion}", databaseName, "Match.mdf", "Match_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithMatchWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/match-webapi:{Match.ImageVersion}")
            .WithName(GetNameSeed("match-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("match")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", Match.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Match.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        Match = Match with
        {
            WebApi = container
        };

        return this;
    }
    #endregion

    #region Taxonomy

    public IContainerEnvironmentBuilderStep WithTaxonomyAdmin()
    {
        int apiPort = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var containerBff = new WebApiBuilder()
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => IdentityServer.WebApi)
            .DependsOnExpression(() => Taxonomy.WebApi)
            .DependsOnExpression(() => ApiGateway)
            .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui-bff:{TaxonomyAdmin.ImageVersion}")
            .WithName(GetNameSeed("taxonomyadminbff.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("taxonomyadminbff")
            //Environment variables are defined here: https://dev.azure.com/STARPLATFORM/STAR/_git/taxonomyAdmin?path=/development/docker/docker-compose.env.yml
            .WithEnvironment("USE_SSL", "true")
            .WithEnvironment("UI_URL_BROWSER", "https://taxonomy-admin-ui.star.localhost")
            .WithEnvironment("UI_URL_SERVER", "https://taxonomy-admin-ui.star.localhost:3000")
            .WithEnvironment("OpenIdConnectSettings__Authority", $"{IdentityServer.WebApi.ToDockerHttpsEndpoint()}/auth")
            .WithEnvironment("OpenIdConnectSettings__ValidIssuer", $"{IdentityServer.WebApi.ToDockerHttpsEndpoint()}/auth")
            .WithEnvironment("OpenIdConnectSettings__ClientId", "TaxonomyAdmin")
            .WithEnvironment("OpenIdConnectSettings__ClientSecret", "SecretFromAzureKeyvault")
            .WithEnvironment("TaxonomyAdminBffOptions__IdentityServerBasePath", "/bff/duendebff")
            .WithEnvironment("TaxonomyAdminBffOptions__SessionLifetime", "60")
            .WithEnvironment("TaxonomyAdminBffOptions__TaxonomyServiceUrl", $"{ApiGateway.ToDockerHttpsEndpoint()}")
            .WithEnvironment("TaxonomyAdminBffOptions__UmbracoServiceUrl", "https://umbracopoc.star.localhost") //TODO: fix me
            .WithEnvironment("TaxonomyAdminBffOptions__RedisHosts", "redis-1:6379,redis-2:6379,redis-3:6379")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisPassword", "bffpassword")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisUserName", "taxonomyadminbff")
            .WithEnvironment("TaxonomyAdminBffOptions__RedisPrefix", "taxonomyadminbff")
            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .WithPortBinding(apiPort, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .Build();

        _containers.Add(containerBff);
        TaxonomyAdmin = TaxonomyAdmin with
        {
            BackendForFrontend = containerBff
        };

        int appPort = _webAppPortCounter;
        Increment(ref _webAppPortCounter);
        var containerUi = new WebAppBuilder()
            .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui:{TaxonomyAdmin.ImageVersion}")
            .WithName(GetNameSeed("taxonomyadmin.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("NODE_EXTRA_CA_CERTS", "/etc/ssl/certs/local-ca.crt")
            .WithEnvironment("NEXT_PUBLIC_API_URL", $"https://star.localhost:{appPort}/bff")
            .WithEnvironment("NEXT_PUBLIC_LOGIN_URL", $"https://star.localhost:{appPort}/bff/duendebff/login")
            .WithEnvironment("BFF_URL", $"{TaxonomyAdmin.BackendForFrontend.ToDockerHttpsEndpoint()}")
            .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
            .WithEnvironment("HTTPS_PFX_PASSPHRASE", Constants.LocalPfxPassword)
            .WithEnvironment("WATCHPACK_POLLING", "true")
            .WithPortBinding(appPort, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => TaxonomyAdmin.BackendForFrontend)
            .Build();

        _containers.Add(containerUi);
        TaxonomyAdmin = TaxonomyAdmin with
        {
            WebApp = containerUi
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithTaxonomyDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Taxonomy";
        Taxonomy = Taxonomy with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/taxonomy-db-thin:81", databaseName, "Taxonomy.mdf", "Taxonomy_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }
    public IContainerEnvironmentBuilderStep WithTaxonomyWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/taxonomy:{Taxonomy.ImageVersion}")
            .WithName(GetNameSeed("taxonomybackend.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            //.AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__TaxonomyUserConnectionString", Taxonomy.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("AppSettings__ConceptUriNameSpace", "http://data.star.dk/esco-star/occupation/")
            .WithEnvironment("IdentityServerSettings__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__ValidIssuer", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServer__Audience", "taxonomy")
            .WithEnvironment("UseNewSecurity", "true")
            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .AddLogConfiguration("taxonomy")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Taxonomy.Database)
            //.DependsOnExpression(() => RabbitMqContainer)
            //.DependsOnExpression(() => IdentityServer.WebApi)
            //.DependsOnExpression(() => ApiGateway)
            .Build();

        _containers.Add(container);
        Taxonomy = Taxonomy with
        {
            WebApi = container
        };

        return this;
    }
    #endregion

    #region VirksomhedsIndsats
    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "VirksomhedsIndsats";
        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/virksomhedsindsats-db:{VirksomhedsIndsats.ImageVersion}", databaseName, "VirksomhedsIndsats.mdf", "VirksomhedsIndsats_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/virksomhedsindsats-webapi:{VirksomhedsIndsats.ImageVersion}")
            .WithName(GetNameSeed("virksomhedsindsats-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("virksomhedsindsats")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => VirksomhedsIndsats.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.Borgerkommunikation, (cont) => VirksomhedsIndsats = VirksomhedsIndsats with { EventReceiverBorgerkomm = cont } },
            { StarApplication.VisiteringOgStatus, (cont) => VirksomhedsIndsats = VirksomhedsIndsats with { EventReceiverVisiteringOgStatus = cont } },
            { StarApplication.EksterneData, (cont) => VirksomhedsIndsats = VirksomhedsIndsats with { EventReceiverEksterneData = cont } },
            { StarApplication.Taxonomy, (cont) => VirksomhedsIndsats = VirksomhedsIndsats with { EventReceiverTaxonomy = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/virksomhedsindsats-{x.GetValueForDockerImage()}-eventreceiver:{VirksomhedsIndsats.ImageVersion}",
            NameSeedPrefix: "virksomhedsindsats",
            ConnectionStringConfigurationName: "ConnectionStrings__VirksomhedsIndsatsUserConnectionString",
            DatabaseContext: VirksomhedsIndsats.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region VisiteringOgStatus
    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusDb()
    {
        //UsernamePasswordSet credentialSet = new(
        //    AppCredential: new("VisiteringOgStatus_user", "VisiteringOgStatus_user123@"),
        //    DeployCredentials: new("VisiteringOgStatusn_Deploy", "VisiteringOgStatus_Deploy123@"),
        //    BatchjobCredentials: null);
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "VisiteringOgStatus";
        VisiteringOgStatus = VisiteringOgStatus with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/visiteringogstatus-db:{VisiteringOgStatus.ImageVersion}", databaseName, "VisiteringOgStatus.mdf", "VisiteringOgStatus_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/visiteringogstatus-webapi:{VisiteringOgStatus.ImageVersion}")
            .WithName(GetNameSeed("visiteringogstatus-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("visiteringogstatus")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", VisiteringOgStatus.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => VisiteringOgStatus.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        VisiteringOgStatus = VisiteringOgStatus with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.EksterneData, (cont) => VisiteringOgStatus = VisiteringOgStatus with { EventReceiverEksterneData = cont } },
            { StarApplication.Borgerkommunikation, (cont) => VisiteringOgStatus = VisiteringOgStatus with { EventReceiverBorgerkomm = cont } },
            { StarApplication.DFDG, (cont) => VisiteringOgStatus = VisiteringOgStatus with { EventReceiverDFDG = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/visiteringogstatus-{x.GetValueForDockerImage()}-eventreceiver:{VisiteringOgStatus.ImageVersion}",
            //ImageName: $"visiteringogstatus-borgerkomm-eventreceiver:latest",
            NameSeedPrefix: "visiteringogstatus",
            ConnectionStringConfigurationName: "ConnectionStrings__VisiteringOgStatusUserConnectionString",
            DatabaseContext: VisiteringOgStatus.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region Ydelsesudstilling
    public IContainerEnvironmentBuilderStep WithYdelsesudstillingDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Ydelsesudstilling";
        Ydelsesudstilling = Ydelsesudstilling with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles($"starplatform.azurecr.io/ydelsesudstilling-db:{Ydelsesudstilling.ImageVersion}", databaseName, "Ydelsesudstilling.mdf", "Ydelsesudstilling_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithYdelsesudstillingWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/ydelsesudstilling-webapi:{Ydelsesudstilling.ImageVersion}")
            .WithName(GetNameSeed("ydelsesudstilling-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("ydelsesudstilling")
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("YdelsesudstillingUserConnectionString", Ydelsesudstilling.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDb!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => Ydelsesudstilling.Database)
            .DependsOnExpression(() => RabbitMqContainer)
            .DependsOnExpression(() => ProfileDataDb)
            .Build();

        _containers.Add(container);
        Ydelsesudstilling = Ydelsesudstilling with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithYdelsesudstillingEventReceiver(params StarApplication[] publisherApplications)
    {
        var map = new Dictionary<StarApplication, Action<EventReceiverContainer>>
        {
            { StarApplication.VisiteringOgStatus, (cont) => Ydelsesudstilling = Ydelsesudstilling with { EventReceiverVisiteringOgStatus = cont } },
            { StarApplication.Taxonomy, (cont) => Ydelsesudstilling = Ydelsesudstilling with { EventReceiverTaxonomy = cont } },
            { StarApplication.EksterneData, (cont) => Ydelsesudstilling = Ydelsesudstilling with { EventReceiverEksterneData = cont } },
            { StarApplication.Borgerkommunikation, (cont) => Ydelsesudstilling = Ydelsesudstilling with { EventReceiverBorgerkomm = cont } },
        };

        var args = publisherApplications.Select(x => new EventReceiverArgs(
            Name: x.GetValueForDockerImage(),
            ImageName: $"starplatform.azurecr.io/ydelsesudstilling-{x.GetValueForDockerImage()}-eventreceiver:{Ydelsesudstilling.ImageVersion}",
            NameSeedPrefix: "ydelsesudstilling",
            ConnectionStringConfigurationName: "ConnectionStrings__YdelsesudstillingUserConnectionString",
            DatabaseContext: Ydelsesudstilling.Database,
            InitializationAction: map[x]
        ));
        return WithEventReceiver(args);
    }
    #endregion

    #region IdentityServer
    public IContainerEnvironmentBuilderStep WithIdentityServerDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "IdentityServer";
        IdentityServer = IdentityServer with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/identityserver-db-crossdomaintest:2023.4.8", databaseName, "IdentityServer.mdf", "IdentityServer_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithIdentityServerDbSeeder()
    {
        var container = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/identityserverseeder:8-RC")
            .WithName(GetNameSeed($"{IdentityServer.BaseName()}-seeder"))

            .WithEnvironment("ConnectionString", IdentityServer.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("AZURE_CLIENT_ID", "f00980cc-3892-4dd4-9668-93d300d33830")
            .WithEnvironment("AZURE_CLIENT_SECRET", ".lT8Q~OTWByg_kluhuoFm6l1cpaMyjAtcu6CYatc") //Will expire at some point
            .WithEnvironment("AZURE_TENANT_ID", "d27e77b3-7f2d-4911-a163-d08478a39d75")
            .WithEnvironment("AZURE_KEYVAULT_URL", "https://starplatformtest.vault.azure.net/")
            .DependsOnExpression(() => IdentityServer.Database)
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .Build();

        _containers.Add(container);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithIdentityServer()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/identityserverbackend:{IdentityServer.ImageVersion}")
            .WithName(GetNameSeed(IdentityServer.BaseName()))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionString", IdentityServer.Database!.GetConnectionString(IsLocalHost))
            .AddLogConfiguration("identityserverbackend")
            .WithEnvironment("IssuerUri", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("UserAccessRestService__BaseUrl", AuthAccess.ToDockerHttpsWebServiceUserEndpoint(GetNameSeed(AuthAccess.BaseName())))
            .WithEnvironment("UserAccessRestService__GetAccessScopesPath", "/accessscopes/{subjectSerialNumber}/{organisationCode}/{organisationType}/{domainName}")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => IdentityServer.Database)
            .Build();

        _containers.Add(container);
        IdentityServer = IdentityServer with
        {
            WebApi = container
        };
        return this;
    }
    #endregion

    #region AuthAccess
    public IContainerEnvironmentBuilderStep WithAuthAccessDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "AuthAccessEngineDb";
        AuthAccess = AuthAccess with
        {
            Database = new DatabaseContext(_databaseServer, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/authaccess-db-thin:2023.4.20", databaseName, "AuthAccessEngineDb.mdf", "AuthAccessEngineDb_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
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
            .WithEnvironment("ConnectionStrings__UserConnectionString", AuthAccess.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .WithEnvironment("IdentityServer__Audience", "authaccessengine")
            .WithEnvironment("IdentityServer__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServer__ValidIssuer", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("STAR_UseNewIam", "true")
            .WithEnvironment("AppSettings__JwtTokenValidationDisabled", "false")
            .AddLogConfiguration("authaccess")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => IdentityServer.WebApi)
            .DependsOnExpression(() => AuthAccess.Database)
            .Build();

        _containers.Add(container);
        AuthAccess = AuthAccess with
        {
            WebApi = container
        };
        return this;
    }

    #endregion

    #region Jobnet
    public IContainerEnvironmentBuilderStep WithJobnet()
    {
        var sqlServer = _containers.OfType<MsSqlContainer>().Single();
        var port = sqlServer.GetMappedPublicPort(1433);
        string conStr = ConnectionStringBuilder.BuildConnectionString($"{sqlServer.Name},{port}", "umbracoDb");
        
        int cmsPort = _webAppPortCounter;
        Increment(ref _webAppPortCounter);
        var containerCms = new WebAppBuilder()
            .WithImage($"starplatform.azurecr.io/borger-cms:{JobnetApp.ImageVersion}") //let's use the same image tag as the parent application
            .WithName(GetNameSeed("borger-cms.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("USE_SSL", true.ToString())
            .WithEnvironment("ConnectionStrings__umbracoDbDSN", conStr)
            .WithEnvironment("ConnectionStrings__umbracoDbDSN_ProviderName", "Microsoft.Data.SqlClient")
            .WithPortBinding(cmsPort, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .Build();

        _containers.Add(containerCms);
        JobnetApp = JobnetApp with
        {
            Cms = new CmsEnvironment(containerCms, sqlServer)
        };

        //int apiPort = _webApiPortCounter;
        //Increment(ref _webApiPortCounter);

        //var containerBff = new WebApiBuilder()
        //    .DependsOnExpression(() => _initContainer)
        //    .DependsOnExpression(() => IdentityServer.WebApi)
        //    .DependsOnExpression(() => Taxonomy.WebApi)
        //    .DependsOnExpression(() => ApiGateway)
        //    .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui-bff:{TaxonomyAdmin.ImageVersion}")
        //    .WithName(GetNameSeed("taxonomyadminbff.star.localhost"))
        //    .WithCleanUp(DoCleanUp)
        //    .WithNetwork(_network)
        //    .AddLogConfiguration("taxonomyadminbff")
        //    //Environment variables are defined here: https://dev.azure.com/STARPLATFORM/STAR/_git/taxonomyAdmin?path=/development/docker/docker-compose.env.yml
        //    .WithEnvironment("USE_SSL", "true")
        //    .WithEnvironment("UI_URL_BROWSER", "https://taxonomy-admin-ui.star.localhost")
        //    .WithEnvironment("UI_URL_SERVER", "https://taxonomy-admin-ui.star.localhost:3000")
        //    .WithEnvironment("OpenIdConnectSettings__Authority", $"{IdentityServer.WebApi.ToDockerHttpsEndpoint()}/auth")
        //    .WithEnvironment("OpenIdConnectSettings__ValidIssuer", $"{IdentityServer.WebApi.ToDockerHttpsEndpoint()}/auth")
        //    .WithEnvironment("OpenIdConnectSettings__ClientId", "TaxonomyAdmin")
        //    .WithEnvironment("OpenIdConnectSettings__ClientSecret", "SecretFromAzureKeyvault")
        //    .WithEnvironment("TaxonomyAdminBffOptions__IdentityServerBasePath", "/bff/duendebff")
        //    .WithEnvironment("TaxonomyAdminBffOptions__SessionLifetime", "60")
        //    .WithEnvironment("TaxonomyAdminBffOptions__TaxonomyServiceUrl", $"{ApiGateway.ToDockerHttpsEndpoint()}")
        //    .WithEnvironment("TaxonomyAdminBffOptions__UmbracoServiceUrl", "https://umbracopoc.star.localhost") //TODO: fix me
        //    .WithEnvironment("TaxonomyAdminBffOptions__RedisHosts", "redis-1:6379,redis-2:6379,redis-3:6379")
        //    .WithEnvironment("TaxonomyAdminBffOptions__RedisPassword", "bffpassword")
        //    .WithEnvironment("TaxonomyAdminBffOptions__RedisUserName", "taxonomyadminbff")
        //    .WithEnvironment("TaxonomyAdminBffOptions__RedisPrefix", "taxonomyadminbff")
        //    .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
        //    .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
        //    .WithPortBinding(apiPort, 443)
        //    .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
        //    .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
        //    .Build();

        //_containers.Add(containerBff);
        //TaxonomyAdmin = TaxonomyAdmin with
        //{
        //    BackendForFrontend = containerBff
        //};

        //int appPort = _webAppPortCounter;
        //Increment(ref _webAppPortCounter);
        //var containerUi = new WebAppBuilder()
        //    .WithImage($"starplatform.azurecr.io/taxonomy-admin-ui:{TaxonomyAdmin.ImageVersion}")
        //    .WithName(GetNameSeed("taxonomyadmin.star.localhost"))
        //    .WithCleanUp(DoCleanUp)
        //    .WithNetwork(_network)
        //    .WithEnvironment("NODE_EXTRA_CA_CERTS", "/etc/ssl/certs/local-ca.crt")
        //    .WithEnvironment("NEXT_PUBLIC_API_URL", $"https://star.localhost:{appPort}/bff")
        //    .WithEnvironment("NEXT_PUBLIC_LOGIN_URL", $"https://star.localhost:{appPort}/bff/duendebff/login")
        //    .WithEnvironment("BFF_URL", $"{TaxonomyAdmin.BackendForFrontend.ToDockerHttpsEndpoint()}")
        //    .WithEnvironment("HTTPS_PFX_PATH", Constants.LocalPfxPath)
        //    .WithEnvironment("HTTPS_PFX_PASSPHRASE", Constants.LocalPfxPassword)
        //    .WithEnvironment("WATCHPACK_POLLING", "true")
        //    .WithPortBinding(appPort, 443)
        //    .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
        //    .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
        //    .DependsOnExpression(() => _initContainer)
        //    .DependsOnExpression(() => TaxonomyAdmin.BackendForFrontend)
        //    .Build();

        //_containers.Add(containerUi);
        //TaxonomyAdmin = TaxonomyAdmin with
        //{
        //    WebApp = containerUi
        //};

        return this;
    }


    #endregion

    public IContainerEnvironmentBuilderStep WithApiGateway()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var apiGateway = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/apigateway:2023.4.10")
            .WithName(GetNameSeed("apigateway.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("apigateway")
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("IdentityServerSettings__DiscoveryUrl", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__ValidIssuer", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironmentIfValueNotNull("YarpProxyAddressesSettings__TaxonomyBackend", Taxonomy.ToDockerHttpsEndpoint(GetNameSeed(Taxonomy.BaseName())))

            .WithEnvironment("FeatureManagement__ShowMicrosoftPersonallyIdentifiableInformationInLogs", "true")
            .WithEnvironment("FeatureManagement__DisableAllRevocationChecks", "true")
            .WithEnvironment("FeatureManagement__EnableUnsecureHttpTraffic", "false")
            .WithEnvironment("ProviderOptions__CertificateForwardingHeader", "X-Forwarded-Tls-Client-Cert")
            .WithEnvironment("taxonomysecret", "FIG58wIi2zq2VD93")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => IdentityServer.WebApi)
            .Build();

        ApiGateway = apiGateway;

        _containers.Add(apiGateway);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithRabbitMq()
    {
        int portServer = _rabbitMqServerPortCounter;
        int portManagementUi = _rabbitMqGuiPortCounter;
        Increment(ref _rabbitMqServerPortCounter);
        Increment(ref _rabbitMqGuiPortCounter);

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
        Increment(ref _webApiPortCounter);
        var container = new WebAppBuilder()
            .WithImage("starplatform.azurecr.io/lss-webapp:latest-stable")
            //.WithImage("lss-webapp:latest")
            .AddLogConfiguration("lss")
            .WithName(GetNameSeed("lss-webapp.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("IgnoreClientCertificate", "true")
            .WithEnvironment("AppSettings__LoginPath", "/Security/SamlReceiver")
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.LSSClientCertInfo.Password)
            .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSClientCertInfo.SubjectName)
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", Constants.LocalPfxPath)
            .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", Constants.LocalPfxPassword)
            //.WithEnvironment("AppSettings__SamlHost", "amportalt13.startest.dk")
            .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            .WithEnvironment("AppSettings__WcfServiceAddress", Dfdg!.ToDockerHttpsEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__JobSearch.BaseUrl", JobSearch.WebApi!.ToDockerHttpsEndpoint())
            .WithEnvironment("AppSettings__Ydelsesudstilling.BaseUrl", "http://" + Dfdg!.ToDockerHttpEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__Taxonomy.BaseUrl", "http://" + Legacy!.ToDockerHttpEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__Kontaktforloeb.BaseUrl", "https://" + GetNameSeed("kontaktforloeb-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Borgerkommunikation.BaseUrl", "https://" + GetNameSeed("borgerkommunikation-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Virksomhedsindsats.BaseUrl", "https://" + GetNameSeed("virksomhedsindsats-webapi.star.localhost"))
            .WithEnvironment("AppSettings__VisiteringOgStatus.BaseUrl", "https://" + GetNameSeed("visiteringogstatus-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Borgerindsats.BaseUrl", "https://" + GetNameSeed("borgerindsats-webapi.star.localhost"))
            .WithEnvironment("AppSettings__EksterneData.BaseUrl", "https://" + GetNameSeed("eksternedata-webapi.star.localhost"))
            .WithEnvironment("AppSettings__ExternalSystemUrl.JobnetGodkendelsesModul", JobnetData!.ToDockerHttpsEndpoint(includeProtocol: false))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), Constants.LocalPfxPath)
            .WithResourceMapping(GetLSSClientCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOnExpression(() => _initContainer)
            .DependsOnExpression(() => JobSearch.WebApi)
            .DependsOnExpression(() => Ydelsesudstilling.WebApi)
            //.DependsOnExpression(() => Taxonomy.WebApi) //TODO: wait for this to be included correctly in crossdomaintest (NOT "Legacy")
            .DependsOnExpression(() => Kontaktforloeb.WebApi)
            .DependsOnExpression(() => Borgerkommunikation.WebApi)
            .DependsOnExpression(() => VirksomhedsIndsats.WebApi)
            .DependsOnExpression(() => EksterneData.WebApi) //TODO: wait for this to be included correctly in crossdomaintest (NOT "Legacy")
            .DependsOnExpression(() => Borgerindsats.WebApi)
            .DependsOnExpression(() => _initContainer)
            .Build();
        _containers.Add(container);

        Lss = container;
        return this;
    }

    public IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder)
    {
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        string webhookSeed = GenerateRandomSeed();

        var webhook = new DockerMockedServer<WebHookMockServerEndpoint>(GetNameSeed($"webhook{webhookSeed}"), httpPort, httpsPort, new WebHookMockServerEndpoint(scriptSubFolder));
        Webhooks.Add(webhook);
        return WithCustomMockServer(webhook);
    }

    public IContainerEnvironmentBuilderStep WithMockServerDawa(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dawa);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        Dawa = new DockerMockedServer<DawaMockServerEndpoint>(GetNameSeed("dawa"), httpPort, httpsPort, new DawaMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dawa);
    }

    public IContainerEnvironmentBuilderStep WithMockServerDfdg(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Dfdg);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        Dfdg = new DockerMockedServer<DfdgMockServerEndpoint>(GetNameSeed("dfdg"), httpPort, httpsPort, new DfdgMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Dfdg);
    }

    public IContainerEnvironmentBuilderStep WithMockServerJobnet(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.JobnetData);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        JobnetData = new DockerMockedServer<JobnetMockServerEndpoint>(GetNameSeed("jobnet"), httpPort, httpsPort, new JobnetMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(JobnetData);
    }

    public IContainerEnvironmentBuilderStep WithMockServerLegacy(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Legacy);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        Legacy = new DockerMockedServer<LegacyMockServerEndpoint>(GetNameSeed("legacy"), httpPort, httpsPort, new LegacyMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Legacy);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroSearch(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroSearch);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        AnkiroSearch = new DockerMockedServer<AnkiroSearchMockServerEndpoint>(GetNameSeed("ankiro-search"), httpPort, httpsPort, new AnkiroSearchMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroSearch);
    }

    public IContainerEnvironmentBuilderStep WithMockServerAnkiroManagement(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.AnkiroManagement);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        AnkiroManagement = new DockerMockedServer<AnkiroManagementMockServerEndpoint>(GetNameSeed("ankiro-management"), httpPort, httpsPort, new AnkiroManagementMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(AnkiroManagement);
    }

    public IContainerEnvironmentBuilder Build()
    {
        return this;
    }

    private IContainerEnvironmentBuilderStep WithEventReceiver(IEnumerable<EventReceiverArgs> args)
    {
        var list = args.ToList();
        if (!list.Any())
        {
            throw new ArgumentException("Please specify at least one publisher application as argument");
        }

        foreach (EventReceiverArgs arg in list)
        {
            BeforeEventReceiverStartValidation(arg);

            EventReceiverContainer container = new EventReceiverContainerBuilder()
                .WithImage(arg.ImageName)
                .WithName(GetNameSeed($"{arg.NameSeedPrefix}-{arg.Name}-eventreceiver.star.localhost"))
                .WithCleanUp(DoCleanUp)
                .AddLogConfiguration(arg.NameSeedPrefix + "-eventreceiver")
                .WithNetwork(_network)
                .AddEventBrokerConfiguration(GetNameSeed)
                .WithEnvironment(arg.ConnectionStringConfigurationName, arg.DatabaseContext!.GetConnectionString(IsLocalHost))
                .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
                .DependsOnExpression(() => _initContainer)
                .DependsOnExpression(() => arg.DatabaseContext!.Access.Container)
                .DependsOnExpression(() => RabbitMqContainer)
                .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
                .WithEnvironment("ClientCertPassword", Constants.ModerniseringFunktionscertifikatCertInfo.Password)
                .WithResourceMapping(GetClientCertificate(), "/https/clientcert.pfx")
                .Build();
            _containers.Add(container);

            arg.InitializationAction?.Invoke(container);
        }

        return this;
    }

    private void BeforeEventReceiverStartValidation(EventReceiverArgs arg)
    {
        if (arg.InitializationAction is null)
        {
            throw new ArgumentException(
                $"Cannot connect EventReceiver from image {arg.ImageName} to publisher application");
        }

        if (arg.DatabaseContext is null)
        {
            throw new ArgumentException($"Cannot connect EventReceiver '{arg.ImageName}' without a database context");
        }

        if (RabbitMqContainer is null)
        {
            throw new ArgumentException($"Cannot connect EventReceiver '{arg.ImageName}' without a rabbit mq container");
        }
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

    private static void Increment(ref int portCounter)
    {
        Interlocked.Increment(ref portCounter);
    }

    public string GetNameSeed(string containerName) => _randomSeed + containerName;

    public async Task StartAsync(Func<IContainerEnvironmentBuilder, Task> onAfterDatabaseStartup)
    {
        await _network.CreateAsync().ConfigureAwait(false);
        _networkCreated = true;

        await _sslTrustStore.CreateAsync().ConfigureAwait(false);
        _sslTrustStoreCreated = true;

        //Set a breakpoint here to get a complete manual docker pull statement list.
        string fullDockerPullDebugString = string.Join(Environment.NewLine, _containers.Select(x => "docker pull " + x.Image.FullName).Distinct());

        await StartDatabaseServer(_dataFilesList);
        await onAfterDatabaseStartup(this);
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        using ContainerExitedObserver containerExitedObserver = ContainerExitedObserver.Start(_containers, cancellationTokenSource);

        List<Task> containerStartTask = _containers.Select(obj => obj.StartAsync(cancellationTokenSource.Token)).ToList();

        try
        {
            await Task.WhenAll(containerStartTask);
        }
        catch (TimeoutException)
        {
            if (containerExitedObserver.ContainerExitedErrorMessage is not null)
            {
                throw new ContainerExitedException(containerExitedObserver.ContainerExitedErrorMessage);
            }
            throw;
        }
    }

    private MsSqlContainer WithSqlServer(int port, string sqlServerContainerName)
    {
        MsSqlContainer container = new MsSqlBuilder()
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
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MsSqlBuilder.WaitUntil(MsSqlBuilder.SaCredentials)))
            .DependsOnExpression(() => _initContainer)
            .Build();
        _containers.Add(container);

        return container;
    }

    private async Task StartDatabaseServer(IEnumerable<DatabaseFiles> dataFilesList)
    {
        await _databaseServer.Container.StartAsync();

        IEnumerable<Task> tasks = dataFilesList.Select(async item =>
        {
            string name = GetNameSeed($"{item.DatabaseName}_dbfiles");
            await using var container = new ContainerBuilder()
                .WithName(name)
                .WithImage(item.ImageName)
                .WithCleanUp(DoCleanUp)
                .Build();

            await container.StartAsync();

            string[] files = { item.DataFile, item.LogFile };

            //Copy database files from source container to real sql server
            foreach (var file in files)
            {
                var sourceFileBytes = await container.ReadFileAsync($"/app/{file}");
                string destinationDataFilePath = $"/var/opt/mssql/data/{file}";
                await _databaseServer.Container.CopyFileAsync(destinationDataFilePath, sourceFileBytes);
            }

            string sql = item.GetCreateDatabaseScript(files[0], files[1]);
            await _databaseServer.Container.ExecScriptAsync(sql, MsSqlBuilder.SaCredentials);

            try
            {
                byte[]? addLoginScriptBytes = await container.ReadFileAsync("/app/AddLogins.sql");
                string sql2 = Encoding.Default.GetString(addLoginScriptBytes);
                await _databaseServer.Container.ExecScriptAsync(sql2, MsSqlBuilder.SaCredentials);
            }
            catch (FileNotFoundException e)
            {
                // TODO: We do need this file but not all have implemented it.
            }

            foreach (string user in item.Credentials.GetAllUserNames())
            {
                string sql3 = $"EXEC sp_change_users_login 'Auto_Fix', '{user}';";
                await _databaseServer.Container.ExecScriptAsync(sql3, MsSqlBuilder.SaCredentials);
            }
        });

        await Task.WhenAll(tasks);
        await _databaseServer.Container.GetExtentedEventWrapper().StartExtentedEvents();
    }

    private static string GenerateRandomSeed() => Guid.NewGuid().ToString("D").Substring(0, 4);
}
public record EventReceiverArgs(string Name, string ImageName, string NameSeedPrefix, string ConnectionStringConfigurationName, DatabaseContext? DatabaseContext, Action<EventReceiverContainer>? InitializationAction);
public record DatabaseContext(DatabaseServer Access, string DatabaseName, UsernamePasswordSet Credentials);
public record DatabaseServer(MsSqlContainer Container, int ExternalPort, string ContainerName);
public record DatabaseFiles(string ImageName, string DatabaseName, string DataFile, string LogFile, UsernamePasswordSet Credentials)
{
    public string GetCreateDatabaseScript(string datafile, string logfile)
    {
        return $@"CREATE DATABASE [{DatabaseName}]
ON ( FILENAME = '/var/opt/mssql/data/{datafile}' )
LOG ON ( FILENAME = '/var/opt/mssql/data/{logfile}' )
FOR ATTACH;";
    }
}