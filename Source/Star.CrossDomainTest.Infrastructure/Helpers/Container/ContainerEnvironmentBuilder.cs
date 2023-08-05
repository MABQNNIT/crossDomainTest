using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using DotNet.Testcontainers.Volumes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using Star.Foundation.Framework.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Star.CrossDomainTest.Infrastructure.Helpers.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilderStep, IContainerEnvironmentBuilder, IAsyncDisposable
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
    public EksternKommunikationEnvironment EksternKommunikation { get; private set; } = new("latest-stable", null, null, null);
    public BorgerkommunikationEnvironment Borgerkommunikation { get; private set; } = new("latest-stable", null, null, null, null, null);
    public VisiteringOgStatusEnvironment VisiteringOgStatus { get; private set; } = new("latest-stable", null, null, null, null, null);
    public KontaktforloebEnvironment Kontaktforloeb { get; private set; } = new("latest-stable", null, null, null, null, null);
    public BorgerindsatsEnvironment Borgerindsats { get; private set; } = new("latest-stable", null, null, null, null, null);
    public VirksomhedsIndsatsEnvironment VirksomhedsIndsats { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public MatchEnvironment Match { get; private set; } = new("latest-stable", null, null);
    public YdelsesudstillingEnvironment Ydelsesudstilling { get; private set; } = new("latest-stable", null, null, null, null, null, null);
    public WebApiContainer? Lss { get; private set; }
    public TaxonomyEnvironment Taxonomy { get; private set; } = new("99", null, null);
    public IdentityServerEnvironment IdentityServer { get; private set; } = new("latest-stable", null, null);
    public AuthAccessEnvironment AuthAccess { get; private set; } = new("RC", null, null);
    public IContainer? ApiGateway { get; private set; }
    public IContainer? RabbitMqContainer { get; private set; }
    public DatabaseContext? ProfileDataDbContainer { get; private set; }
    private readonly DatabaseAccess _databaseAccess;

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

    //below fields are static to ensure that port numbers are calculated across all parallel running tests (==> no port collision)
    private static int _wireMockPortCounter = 6000;
    private static int _sqlPortCounter = 1434;
    private static int _webApiPortCounter = 5010;
    private static int _rabbitMqGuiPortCounter = 15673;
    private static int _rabbitMqServerPortCounter = 5673;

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

        WithInit();

        int port = _sqlPortCounter;
        Increment(ref _sqlPortCounter);
        string sqlServerContainerName = GetNameSeed("sql-server.star.localhost");
        MsSqlContainer sqlContainer = WithSqlServer(port, sqlServerContainerName);
        _databaseAccess = new DatabaseAccess(sqlContainer, port, sqlServerContainerName);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        foreach (IContainer container in _containers)
        {
            await container.DisposeAsync();
        }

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
        ProfileDataDbContainer = new DatabaseContext(_databaseAccess, "ProfileData", credentialSet);
        DatabaseFiles databaseFiles1 = new DatabaseFiles("starplatform.azurecr.io/profiledata-db:3", "BrokerServices", "BrokerServices.mdf", "BrokerServices_log.ldf", credentialSet);
        DatabaseFiles databaseFiles2 = new DatabaseFiles("starplatform.azurecr.io/profiledata-db:3", "ProfileData", "ProfileData.mdf", "ProfileData_log.ldf", credentialSet);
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/borgerindsats-db:13", databaseName, "Borgerindsats.mdf", "Borgerindsats_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", Borgerindsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Borgerindsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        Borgerindsats = Borgerindsats with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerindsatsBorgerkommEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerindsats-borgerkomm-eventreceiver:{Borgerindsats.ImageVersion}")
            .WithName(GetNameSeed("borgerindsats-borgerkomm-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", Borgerindsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerindsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerindsats = Borgerindsats with
        {
            EventReceiverBorgerkomm = container
        };

        return this;
    }
    public IContainerEnvironmentBuilderStep WithBorgerindsatsVisiteringOgStatusEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerindsats-visiteringogstatus-eventreceiver:{Borgerindsats.ImageVersion}")
            .WithName(GetNameSeed("borgerindsats-visiteringogstatus-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", Borgerindsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerindsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerindsats = Borgerindsats with
        {
            EventReceiverVisiteringOgStatus = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerindsatsEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerindsats-eksternedata-eventreceiver:{Borgerindsats.ImageVersion}")
            .WithName(GetNameSeed("borgerindsats-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", Borgerindsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerindsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerindsats = Borgerindsats with
        {
            EventReceiverEksterneData = container
        };

        return this;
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/borgerkommunikation-db:8", databaseName, "BorgerKommunikation.mdf", "BorgerKommunikation_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("BorgerkommunikationUserConnectionString", Borgerkommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Borgerkommunikation.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        Borgerkommunikation = Borgerkommunikation with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerkommunikationBorgerindsatsEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerkomm-borgerindsats-eventreceiver:{Borgerkommunikation.ImageVersion}")
            //.WithImage($"borgerkomm-borgerindsats-eventreceiver:latest") //til test lokalt
            .WithName(GetNameSeed("borgerkomm-borgerindsats-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__BorgerkommunikationUserConnectionString", Borgerkommunikation!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerkommunikation.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerkommunikation = Borgerkommunikation with
        {
            EventReceiverBorgerindsats = container
        };

        return this;
    }
    public IContainerEnvironmentBuilderStep WithBorgerkommunikationVisiteringOgStatusEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerkomm-visiteringogstatus-eventreceiver:{Borgerkommunikation.ImageVersion}")
            //.WithImage($"borgerkomm-visiteringogstatus-eventreceiver:latest") //til test lokalt
            .WithName(GetNameSeed("borgerkomm-visiteringogstatus-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__BorgerkommunikationUserConnectionString", Borgerkommunikation!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerkommunikation.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerkommunikation = Borgerkommunikation with
        {
            EventReceiverVisiteringOgStatus = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerkommunikationEventreceiver(StarApplication publisherApplication)
    {
        var container = new EventReceiverContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerkomm-{publisherApplication.ToString().ToLower()}-eventreceiver:{Borgerkommunikation.ImageVersion}")
            .WithPublisherApplication(publisherApplication)
            .WithName(GetNameSeed($"borgerkomm-{publisherApplication.ToString().ToLower()}-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__BorgerkommunikationUserConnectionString", Borgerkommunikation!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerkommunikation.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        var map = new Dictionary<StarApplication, Action>
        {
            { StarApplication.EksterneData, () => Borgerkommunikation = Borgerkommunikation with { EventReceiverEksterneData = container } },
            { StarApplication.EksterneData, () => Borgerkommunikation = Borgerkommunikation with { EventReceiverEksterneData = container } },
            { StarApplication.EksterneData, () => Borgerkommunikation = Borgerkommunikation with { EventReceiverEksterneData = container } },
        };

        map[publisherApplication]();

        return this;
    }

    public IContainerEnvironmentBuilderStep WithBorgerkommunikationEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/borgerkomm-eksternedata-eventreceiver:{Borgerkommunikation.ImageVersion}")
            //.WithImage($"borgerkomm-eksternedata-eventreceiver:latest")
            .WithName(GetNameSeed("borgerkomm-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__BorgerkommunikationUserConnectionString", Borgerkommunikation!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Borgerkommunikation.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Borgerkommunikation = Borgerkommunikation with
        {
            EventReceiverEksterneData = container
        };

        return this;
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };
        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/jobsearch-db:16", databaseName, "JobSearch.mdf", "JobSearch_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithJobSearchWebApi()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);

        var container = new WebApiBuilder()
            .WithImage($"starplatform.azurecr.io/jobsearch-webapi:{JobSearch.ImageVersion}")
            .WithName(GetNameSeed("jobsearch-webapi.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("JobSearchUserConnectionString", JobSearch.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithEnvironmentIfValueNotNull("DawaClientOptions:PostalCodesEndpoint", Dawa?.Endpoint.GetEndpoint(Dawa.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:ManagementWebServiceAddress", AnkiroManagement?.Endpoint.GetEndpoint(AnkiroManagement.ToDockerHttpEndpoint()))
            .WithEnvironmentIfValueNotNull("AnkiroIndexingOptions:SearchWebServiceAddress", AnkiroSearch?.Endpoint.GetEndpoint(AnkiroSearch.ToDockerHttpEndpoint()))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(JobSearch.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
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
            .WithEnvironment("ConnectionStrings__JobSearchUserConnectionString", JobSearch!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(JobSearch.Database?.Access.Container)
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/eksternkommunikation-db:45", databaseName, "Eksternkommunikation.mdf", "Eksternkommunikation_log.ldf", credentialSet);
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
            .WithEnvironment("UserConnectionString", EksternKommunikation.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(RabbitMqContainer)
            .DependsOn(EksternKommunikation.Database?.Access.Container)
            .Build();
        _containers.Add(container);

        EksternKommunikation = EksternKommunikation with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithEksternkommunikationEventReceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/eksternkommunikation-eventreceiver:{EksternKommunikation.ImageVersion}")
            .WithName(GetNameSeed("eksternkommunikation-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", EksternKommunikation!.Database!.GetConnectionString(IsLocalHost))
            .DependsOn(EksternKommunikation.Database?.Access.Container)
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
            .WithEnvironment("BiStaging", EksterneData.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__BiStaging", EksterneData.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("CorrelationId", correlationId.ToString())
            .WithEntrypoint("dotnet", "Star.EksterneData.EventPublisher.dll", "/name", batchJob.Name)
            .DependsOn(EksterneData.Database?.Access.Container)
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
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials);
        const string databaseName = "Staging_DWH";
        EksterneData = EksterneData with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };
        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/staging_dwh-db:2", databaseName, "Staging_DWH.mdf", "Staging_DWH_log.ldf", credentialSet);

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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/kontaktforloeb-db:4", databaseName, "Kontaktforloeb.mdf", "Kontaktforloeb_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("KontaktforloebUserConnectionString", Kontaktforloeb.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Kontaktforloeb.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        Kontaktforloeb = Kontaktforloeb with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithKontaktforloebBorgerkommEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/kontaktforloeb-borgerkomm-eventreceiver:{Kontaktforloeb.ImageVersion}")
            .WithName(GetNameSeed("kontaktforloeb-borgerkomm-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__KontaktforloebUserConnectionString", Kontaktforloeb!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Kontaktforloeb.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Kontaktforloeb = Kontaktforloeb with
        {
            EventReceiverBorgerkomm = container
        };

        return this;
    }
    public IContainerEnvironmentBuilderStep WithKontaktforloebVisiteringOgStatusEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/kontaktforloeb-visiteringogstatus-eventreceiver:{Kontaktforloeb.ImageVersion}")
            .WithName(GetNameSeed("kontaktforloeb-visiteringogstatus-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__KontaktforloebUserConnectionString", Kontaktforloeb!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Kontaktforloeb.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Kontaktforloeb = Kontaktforloeb with
        {
            EventReceiverVisiteringOgStatus = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithKontaktforloebEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/kontaktforloeb-eksternedata-eventreceiver:{Kontaktforloeb.ImageVersion}")
            .WithName(GetNameSeed("kontaktforloeb-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__KontaktforloebUserConnectionString", Kontaktforloeb!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Kontaktforloeb.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Kontaktforloeb = Kontaktforloeb with
        {
            EventReceiverEksterneData = container
        };

        return this;
    }
    #endregion

    #region Match
    public IContainerEnvironmentBuilderStep WithMatchDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Match";
        Match = Match with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/match-db:3", databaseName, "Match.mdf", "Match_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", Match.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Match.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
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
    public IContainerEnvironmentBuilderStep WithTaxonomyDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Taxonomy";
        Taxonomy = Taxonomy with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/taxonomy-db:1.0.0", databaseName, "../taxonomy/Taxonomy.mdf", "../taxonomy/Taxonomy_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__TaxonomyUserConnectionString", Taxonomy.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("AppSettings__ConceptUriNameSpace", "http://data.star.dk/esco-star/occupation/")
            //.WithEnvironment("IdentityServer__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            //.WithEnvironment("IdentityServer__ValidIssuer", "https://identityserverfrontend.star.localhost/auth")
            .WithEnvironment("IdentityServer__Audience", "taxonomy")
            .AddLogConfiguration("taxonomy")
            .WithEnvironment("LOG_FILE_PATH", "starlogs/taxonomy.log")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Taxonomy.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(IdentityServer.Database?.Access.Container)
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/virksomhedsindsats-db:2", databaseName, "VirksomhedsIndsats.mdf", "VirksomhedsIndsats_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(VirksomhedsIndsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsBorgerkommEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/virksomhedsindsats-borgerkomm-eventreceiver:{VirksomhedsIndsats.ImageVersion}")
            .WithName(GetNameSeed("virksomhedsindsats-borgerkomm-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VirksomhedsIndsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            EventReceiverBorgerkomm = container
        };

        return this;
    }
    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsVisiteringOgStatusEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/virksomhedsindsats-visiteringogstatus-eventreceiver:{VirksomhedsIndsats.ImageVersion}")
            .WithName(GetNameSeed("virksomhedsindsats-visiteringogstatus-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VirksomhedsIndsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            EventReceiverVisiteringOgStatus = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/virksomhedsindsats-eksternedata-eventreceiver:{VirksomhedsIndsats.ImageVersion}")
            .WithName(GetNameSeed("virksomhedsindsats-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VirksomhedsIndsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            EventReceiverEksterneData = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVirksomhedsIndsatsTaxonomyEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/virksomhedsindsats-taxonomy-eventreceiver:{VirksomhedsIndsats.ImageVersion}")
            .WithName(GetNameSeed("virksomhedsindsats-taxonomy-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__VirksomhedsIndsatsUserConnectionString", VirksomhedsIndsats!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VirksomhedsIndsats.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VirksomhedsIndsats = VirksomhedsIndsats with
        {
            EventReceiverTaxonomy = container
        };

        return this;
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
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/visiteringogstatus-db:2", databaseName, "VisiteringOgStatus.mdf", "VisiteringOgStatus_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("UserConnectionString", VisiteringOgStatus.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(VisiteringOgStatus.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        VisiteringOgStatus = VisiteringOgStatus with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/visiteringogstatus-eksternedata-eventreceiver:{VisiteringOgStatus.ImageVersion}")
            .WithName(GetNameSeed("visiteringogstatus-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", VisiteringOgStatus!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VisiteringOgStatus.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VisiteringOgStatus = VisiteringOgStatus with
        {
            EventReceiverEksterneData = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusDFDGEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/visiteringogstatus-dfdg-eventreceiver:{VisiteringOgStatus.ImageVersion}")
            .WithName(GetNameSeed("visiteringogstatus-dfdg-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", VisiteringOgStatus!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VisiteringOgStatus.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VisiteringOgStatus = VisiteringOgStatus with
        {
            EventReceiverDFDG = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithVisiteringOgStatusBorgerkommEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/visiteringogstatus-borgerkomm-eventreceiver:{VisiteringOgStatus.ImageVersion}")
            .WithName(GetNameSeed("visiteringogstatus-borgerkomm-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__UserConnectionString", VisiteringOgStatus!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(VisiteringOgStatus.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        VisiteringOgStatus = VisiteringOgStatus with
        {
            EventReceiverBorgerkomm = container
        };

        return this;
    }
    #endregion

    #region Ydelsesudstilling
    public IContainerEnvironmentBuilderStep WithYdelsesudstillingDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "Ydelsesudstilling";
        Ydelsesudstilling = Ydelsesudstilling with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/ydelsesudstilling-db:3", databaseName, "Ydelsesudstilling.mdf", "Ydelsesudstilling_log.ldf", credentialSet);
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
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("YdelsesudstillingUserConnectionString", Ydelsesudstilling.Database!.GetConnectionString(IsLocalHost))
            .WithEnvironment("ConnectionStrings__ProfileData", ProfileDataDbContainer!.GetConnectionString(IsLocalHost))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(Ydelsesudstilling.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .DependsOn(ProfileDataDbContainer?.Access.Container)
            .Build();

        _containers.Add(container);
        Ydelsesudstilling = Ydelsesudstilling with
        {
            WebApi = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithYdelsesudstillingBorgerkommEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/ydelsesudstilling-borgerkomm-eventreceiver:{Ydelsesudstilling.ImageVersion}")
            .WithName(GetNameSeed("ydelsesudstilling-borgerkomm-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__YdelsesudstillingUserConnectionString", Ydelsesudstilling!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Ydelsesudstilling.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Ydelsesudstilling = Ydelsesudstilling with
        {
            EventReceiverBorgerkomm = container
        };

        return this;
    }
    public IContainerEnvironmentBuilderStep WithYdelsesudstillingVisiteringOgStatusEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/ydelsesudstilling-visiteringogstatus-eventreceiver:{Ydelsesudstilling.ImageVersion}")
            .WithName(GetNameSeed("ydelsesudstilling-visiteringogstatus-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__YdelsesudstillingUserConnectionString", Ydelsesudstilling!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Ydelsesudstilling.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Ydelsesudstilling = Ydelsesudstilling with
        {
            EventReceiverVisiteringOgStatus = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithYdelsesudstillingEksterneDataEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/ydelsesudstilling-eksternedata-eventreceiver:{Ydelsesudstilling.ImageVersion}")
            .WithName(GetNameSeed("ydelsesudstilling-eksternedata-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__YdelsesudstillingUserConnectionString", Ydelsesudstilling!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Ydelsesudstilling.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Ydelsesudstilling = Ydelsesudstilling with
        {
            EventReceiverEksterneData = container
        };

        return this;
    }

    public IContainerEnvironmentBuilderStep WithYdelsesudstillingTaxonomyEventreceiver()
    {
        var container = new ContainerBuilder()
            .WithImage($"starplatform.azurecr.io/ydelsesudstilling-taxonomy-eventreceiver:{Ydelsesudstilling.ImageVersion}")
            .WithName(GetNameSeed("ydelsesudstilling-taxonomy-eventreceiver.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddEventBrokerConfiguration(GetNameSeed)
            .WithEnvironment("ConnectionStrings__YdelsesudstillingUserConnectionString", Ydelsesudstilling!.Database!.GetConnectionString(IsLocalHost))
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(new MicrosoftHostingLifeTimeWaitStrategy()))
            .DependsOn(_initContainer)
            .DependsOn(Ydelsesudstilling.Database?.Access.Container)
            .DependsOn(RabbitMqContainer)
            .Build();
        _containers.Add(container);

        Ydelsesudstilling = Ydelsesudstilling with
        {
            EventReceiverTaxonomy = container
        };

        return this;
    }
    #endregion

    #region IdentityServer
    public IContainerEnvironmentBuilderStep WithIDSDb()
    {
        UsernamePasswordSet credentialSet = new(MsSqlBuilder.SaCredentials, MsSqlBuilder.SaCredentials);

        const string databaseName = "IdentityServer";
        IdentityServer = IdentityServer with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/mssql/server:2017-CU31-ubuntu-18.04", databaseName, "IdentityServer.mdf", "IdentityServer_log.ldf", credentialSet);
        _dataFilesList.Add(databaseFiles);
        return this;
    }

    public IContainerEnvironmentBuilderStep WithIDS()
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
            .WithEnvironment("IdentityServerClientSettings__RedirectUris", "https://taxonomyadmin-t12.star.localhost/bff/signin-oidc") //TODO find ud af hvad dette er for os? Skal det overhovedet med?
            .WithEnvironment("IdentityServerClientSettings__PostLogoutRedirectUris", "https://taxonomyadmin-t12.star.localhost/bff/signout-callback-oidc") //TODO find ud af hvad dette er for os? Skal det overhovedet med?
            .WithEnvironment("AZURE_CLIENT_ID", "f00980cc-3892-4dd4-9668-93d300d33830")
            .WithEnvironment("AZURE_CLIENT_SECRET", "or58Q~T6tEq7prrdlX8zrpWjjhFrzlyRhwCYzbPC") //Will expire at some point
            .WithEnvironment("AZURE_TENANT_ID", "d27e77b3-7f2d-4911-a163-d08478a39d7")
            .WithEnvironment("AZURE_KEYVAULT_URL", "https://starplatformtest.vault.azure.net/")
            .WithEnvironment("UserAccessRestService__BaseUrl", AuthAccess.ToDockerHttpsWebServiceUserEndpoint(GetNameSeed(AuthAccess.BaseName())))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(IdentityServer.Database?.Access.Container)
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

        const string databaseName = "AuthAccessDb";
        AuthAccess = AuthAccess with
        {
            Database = new DatabaseContext(_databaseAccess, databaseName, credentialSet)
        };

        DatabaseFiles databaseFiles = new DatabaseFiles("starplatform.azurecr.io/authdb:7", databaseName, "AuthAccessDb.mdf", "AuthAccessDb_log.ldf", credentialSet);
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
            .WithEnvironment("ConnectionStrings__DefaultConnection", AuthAccess.Database!.GetConnectionString(IsLocalHost))
            .AddLogConfiguration("authaccess")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(AuthAccess.Database?.Access.Container)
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
        Increment(ref _webApiPortCounter);

        var apiGateway = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/apigateway:RC")
            .WithName(GetNameSeed("apigateway.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .AddLogConfiguration("ApiGateway")
            .WithEnvironment("CertificateSettings__AllowedIssuers__0", "CN=STARDFDG-CA, DC=int, DC=startest, DC=dk")
            .WithEnvironment("IdentityServerSettings__DiscoveryUrl", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__Authority", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("IdentityServerSettings__ValidIssuer", IdentityServer.ToDockerHttpsEndpoint(GetNameSeed(IdentityServer.BaseName())))
            .WithEnvironment("YarpProxyAddressesSettings__TaxonomyBackend", Taxonomy.ToDockerHttpsEndpoint(GetNameSeed(Taxonomy.BaseName())))
            .WithEnvironment("AZURE_CLIENT_ID", "f00980cc-3892-4dd4-9668-93d300d33830")
            .WithEnvironment("AZURE_CLIENT_SECRET", "or58Q~T6tEq7prrdlX8zrpWjjhFrzlyRhwCYzbPC") //Will expire at some point
            .WithEnvironment("AZURE_TENANT_ID", "d27e77b3-7f2d-4911-a163-d08478a39d7")
            .WithEnvironment("AZURE_KEYVAULT_URL", "https://starplatformtest.vault.azure.net/")
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .DependsOn(IdentityServer.WebApi)
            .DependsOn(Taxonomy.WebApi)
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
        var container = new WebApiBuilder()
            .WithImage("starplatform.azurecr.io/lss-webapp:14")
            .WithName(GetNameSeed("lss-webapp.star.localhost"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(_network)
            .WithEnvironment("AppSettings__LoginPath", "/Security/SamlReceiver")
            .WithEnvironment("ClientCertFileName", "/https/clientcert.pfx")
            .WithEnvironment("ClientCertPassword", Constants.LSSClientCertPassword)
            .WithEnvironment("LssFunctionCertificateSubjectName", Constants.LSSCertSubjectName)
            .WithEnvironment("AppSettings__SamlHost", "amportalt13.startest.dk")
            .WithEnvironment("AppSettings__SamlTarget", "LssDocker")
            .WithEnvironment("AppSettings__WcfServiceAddress", Dfdg!.ToDockerHttpsEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__JobSearch.BaseUrl", JobSearch.WebApi!.ToDockerHttpsEndpoint())
            //.WithEnvironment("AppSettings__JobSearch.BaseUrl", "https://" + GetNameSeed("jobsearch-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Ydelsesudstilling.BaseUrl", "http://" + Dfdg!.ToDockerHttpEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__Taxonomy.BaseUrl", "http://" + Legacy!.ToDockerHttpEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__Kontaktforloeb.BaseUrl", "https://" + GetNameSeed("kontaktforloeb-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Borgerkommunikation.BaseUrl", "https://" + GetNameSeed("borgerkommunikation-webapi.star.localhost"))
            .WithEnvironment("AppSettings__Virksomhedsindsats.BaseUrl", "https://" + GetNameSeed("virksomhedsindsats-webapi.star.localhost"))
            .WithEnvironment("AppSettings__VisiteringOgStatus.BaseUrl", "https://" + GetNameSeed("visiteringogstatus-webapi.star.localhost"))
            .WithEnvironment("AppSettings__EksterneData.BaseUrl", "http://" + Legacy!.ToDockerHttpEndpoint(includeProtocol: false))
            .WithEnvironment("AppSettings__ExternalSystemUrl.JobnetGodkendelsesModul", Jobnet!.ToDockerHttpsEndpoint(includeProtocol: false))
            .WithPortBinding(port, 443)
            .WithResourceMapping(GetLocalCertificate(), "/https/local.pfx")
            .WithResourceMapping(GetLSSClientCertificate(), "/https/clientcert.pfx")
            .WithVolumeMount(_sslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .DependsOn(_initContainer)
            .Build();
        _containers.Add(container);

        Lss = container;
        return this;
    }

    public IContainerEnvironmentBuilderStep WithLssForSit()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);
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
            .DependsOn(_initContainer)
            .Build();
        _containers.Add(container);

        Lss = container;

        return this;
    }

    public IContainerEnvironmentBuilderStep WithMockServerWebHook(string scriptSubFolder)
    {
        EnsureOnlyOneInstance(x => x.Webhook);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        Webhook = new DockerMockedServer<WebHookMockServerEndpoint>(GetNameSeed("webhook"), httpPort, httpsPort, new WebHookMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Webhook);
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
        EnsureOnlyOneInstance(x => x.Jobnet);
        int httpPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        int httpsPort = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);

        Jobnet = new DockerMockedServer<JobnetMockServerEndpoint>(GetNameSeed("jobnet"), httpPort, httpsPort, new JobnetMockServerEndpoint(scriptSubFolder));
        return WithCustomMockServer(Jobnet);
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

    private void Increment(ref int portCounter)
    {
        Interlocked.Increment(ref portCounter);
    }

    public string GetNameSeed(string containerName) => _randomSeed + containerName;

    public async Task StartAsync()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        _networkCreated = true;

        await _sslTrustStore.CreateAsync().ConfigureAwait(false);
        _sslTrustStoreCreated = true;

        //Set a breakpoint here to get a complete manual docker pull statement list.
        string fullDockerPullDebugString = string.Join(Environment.NewLine, _containers.Select(x => "docker pull " + x.Image.FullName));

        await StartDatabaseServer(_dataFilesList);

        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        using ContainerExitedObserver containerExitedObserver = ContainerExitedObserver.Start(_containers, cancellationTokenSource);

        List<Task> containerStartTask = _containers.Select(obj => obj.StartAsync(cancellationTokenSource.Token)).ToList();

        await Task.WhenAll(containerStartTask);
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
            .DependsOn(_initContainer)
            .Build();
        _containers.Add(container);

        return container;
    }

    private async Task StartDatabaseServer(IEnumerable<DatabaseFiles> dataFilesList)
    {
        await _databaseAccess.Container.StartAsync();

        foreach (DatabaseFiles item in dataFilesList.AsParallel())
        {
            string name = GetNameSeed($"{item.DatabaseName}_dbfiles");
            var container = new ContainerBuilder()
                .WithName(name)
                .WithImage(item.ImageName)
                .WithCleanUp(DoCleanUp)
                .Build();

            await container.StartAsync();

            var files = new[] { item.DataFile, item.LogFile };

            //Copy database files from source container to real sql server
            foreach (var file in files)
            {
                var sourceFileBytes = await container.ReadFileAsync($"/app/{file}");
                string destinationDataFilePath = $"/var/opt/mssql/data/{file}";
                await _databaseAccess.Container.CopyFileAsync(destinationDataFilePath, sourceFileBytes);
            }
            var addLoginScriptBytes = await container.ReadFileAsync($"/app/AddLogins.sql");

            string sql = item.GetCreateDatabaseScript(files[0], files[1]);

            await _databaseAccess.Container.ExecScriptAsync(sql, MsSqlBuilder.SaCredentials);
            var sql2 = Encoding.Default.GetString(addLoginScriptBytes);
            await _databaseAccess.Container.ExecScriptAsync(sql2, MsSqlBuilder.SaCredentials);

            foreach (var user in item.Credentials.GetAllUserNames())
            {
                string sql3 = $"EXEC sp_change_users_login 'Auto_Fix', '{user}';";
                await _databaseAccess.Container.ExecScriptAsync(sql3, MsSqlBuilder.SaCredentials);
            }
            await container.DisposeAsync();
        }
    }
}

public record DatabaseContext(DatabaseAccess Access, string DatabaseName, UsernamePasswordSet Credentials);

public record DatabaseAccess(MsSqlContainer Container, int ExternalPort, string ContainerName);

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