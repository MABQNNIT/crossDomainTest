using DotNet.Testcontainers.Images;
using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;
using Star.Foundation.TestFramework.Authorization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

internal class ContainerEnvironmentBuilder : IContainerEnvironmentBuilder, IAsyncDisposable
{
    public const bool IsLocalHost = false;
    public const bool DoCleanUp = true;
    public bool _disposed;
    public ContainerEnvironmentBuilderContext Context { get; }
    public const string InitContainer = "init-container";

    internal ContainerEnvironmentBuilder()
    {
        Context = new ContainerEnvironmentBuilderContext();

        StarLogger.Instance.MinLogLevel = LogLevel.Warning;

        //Init container populere SSL store før andre containers bliver givet det.
        AddInitContainer();

        var sqlServerContainerName = Context.GetName("sql-server");
        var sqlPort = PortManager.Instance.GetIncrementedSqlPort(sqlServerContainerName);
        var sqlContainer = WithSqlServer(sqlPort, sqlServerContainerName);
        Context.ContainerEnvironment.DatabaseServer = new DatabaseServer(sqlContainer, sqlPort, sqlServerContainerName);
    }

    internal ContainerEnvironmentBuilder(IContainerEnvironmentCustomizations customizations) : this()
    {
        Context.Customizations = customizations;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        var tasks = Context.Containers.Select(container => container.DisposeAsync().AsTask()).ToArray();
        await Task.WhenAll(tasks);

        if (Context.NetworkCreated)
        {
            await Context.Network.DeleteAsync().ConfigureAwait(false);
        }

        await Context.Network.DisposeAsync().ConfigureAwait(false);

        if (Context.SslTrustStoreCreated)
        {
            await Context.SslTrustStore.DeleteAsync();
        }

        await Context.SslTrustStore.DisposeAsync();

        _disposed = true;
    }

    public async Task<IContainerEnvironment> StartEnvironment(Func<IContainerEnvironment, Task> onAfterDatabaseStartup)
    {
        await SetupNetworkAndTrustStoreAsync();
        await StartDatabaseServerAndSeedAsync();

        //Set a breakpoint here to get a complete manual docker pull statement list.
        var fullDockerPullDebugString = string.Join(Environment.NewLine,
            Context.Containers.Select(x => "docker pull " + x.Image.FullName).Distinct());
        Console.WriteLine("The following are the distinct Docker pull commands for the images:");
        Console.WriteLine(fullDockerPullDebugString);

        await onAfterDatabaseStartup(Context.ContainerEnvironment);

        await StartContainersAndObserveExitAsync();
        Context.ContainerEnvironment.Containers = new List<IContainer>(Context.Containers).AsReadOnly();
        Context.ContainerEnvironment.Disposable = this;
        return Context.ContainerEnvironment;
    }

    private async Task SetupNetworkAndTrustStoreAsync()
    {
        await Context.Network.CreateAsync().ConfigureAwait(false);
        Context.NetworkCreated = true;
        await Context.SslTrustStore.CreateAsync().ConfigureAwait(false);
        Context.SslTrustStoreCreated = true;

        Console.WriteLine("Network and SSL Trust Store have been successfully created.");
    }

    private async Task StartDatabaseServerAndSeedAsync()
    {
        await StartDatabaseServer(Context.DataFilesList);
        await SeedDatabases(Context.DatabaseSeeds);

        Console.WriteLine("Database server has started and databases have been seeded successfully.");
    }

    private async Task StartContainersAndObserveExitAsync()
    {
        var cancellationTokenSource = new CancellationTokenSource();
        using var containerExitedObserver = ContainerExitedObserver.Start(Context.Containers, cancellationTokenSource);

        foreach (var eventReceiverAction in Context.EventReceiverActions)
        {
            eventReceiverAction.Invoke(Context.Applications);
        }

        try
        {
            var containerStartTasks = Context.Containers.Select(obj => obj.StartAsync(cancellationTokenSource.Token)).ToList();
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

    private void AddInitContainer()
    {
        Context.InitContainer = new ContainerBuilder()
            .WithImage("starplatform.azurecr.io/initcontainer:temp7")
            .WithName(Context.GetName("init-container"))
            .WithCleanUp(DoCleanUp)
            .WithNetwork(Context.Network)
            .WithVolumeMount(Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadWrite)
            .Build();

        Context.Containers.Add(Context.InitContainer);
    }

    private MsSqlContainer WithSqlServer(int port, string sqlServerContainerName)
    {
        var container = new MsSqlBuilder()
            .WithNetwork(Context.Network)
            .WithImage("mcr.microsoft.com/mssql/server:2022-CU12-ubuntu-22.04")
            .WithName(sqlServerContainerName)
            .WithContainerName(sqlServerContainerName)
            .WithExternalPort(port)
            .WithExposedPort(port)
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("MSSQL_SA_PASSWORD", MsSqlBuilder.SaCredentials.Password)
            .WithCleanUp(DoCleanUp)
            .WithPortBinding(port, 1433)
            .WithVolumeMount(Context.SslTrustStore, "/etc/ssl/certs", AccessMode.ReadOnly)
            .WithWaitStrategy(Wait.ForUnixContainer()
                .AddCustomWaitStrategy(new MsSqlBuilder.WaitUntil(MsSqlBuilder.SaCredentials)))
            .DependsOnExpression(() => Context.InitContainer)
            .Build();
        Context.Containers.Add(container);

        return container;
    }

    private class TableItem
    {
        public TableItem(string schema, string table)
        {
            Schema = schema;
            Table = table;
        }

        public string Schema { get; }
        public string Table { get; }
    }

    private static async Task SeedDatabases(IEnumerable<DatabaseSeed> databaseSeeds)
    {
        foreach (var databaseSeed in databaseSeeds)
        {
            var connectionString = databaseSeed.Database.GetConnectionString(true);

            if (databaseSeed.Database.DatabaseName == "VirksomhedsIndsats")
            {
                var tables = GetTables(connectionString).ToList();
            }

            await databaseSeed.InsertData(connectionString, new TestDataSecurityContext());
        }
    }

    private static IEnumerable<TableItem> GetTables(string connectionString)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            using (SqlCommand command = new SqlCommand("select schema_name(SCHEMA_ID) [Schema], name from  sys.tables order by 1, 2", connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string schema = (string)reader["Schema"];
                        string name = (string)reader["name"];

                        yield return new TableItem(schema, name);
                    }
                }
            }
        }
    }

    private async Task StartDatabaseServer(IEnumerable<DatabaseFiles> dataFilesList)
    {
        await Context.ContainerEnvironment.DatabaseServer.Container.StartAsync();

        IEnumerable<Task> tasks = dataFilesList.Select(async item =>
        {
            var name = Context.GetName($"{item.DatabaseName}_dbfiles");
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
                await Context.ContainerEnvironment.DatabaseServer.Container.CopyAsync(
                    sourceFileBytes,
                    destinationDataFilePath,
                    // Allow file write access for SQL Server to automatically upgrade from SQL Server 2017 to 2022 format
                    Unix.FileMode777);
            }

            var sql = item.GetCreateDatabaseScript(files[0], files[1]);
            await Context.ContainerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql, MsSqlBuilder.SaCredentials);

            var addLoginScriptBytes = await container.ReadFileAsync("/app/AddLogins.sql");
            var sql2 = Encoding.Default.GetString(addLoginScriptBytes);
            await Context.ContainerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql2, MsSqlBuilder.SaCredentials);

            foreach (var user in item.Credentials.GetAllUserNames())
            {
                var sql3 = $"EXEC sp_change_users_login 'Auto_Fix', '{user}';";
                await Context.ContainerEnvironment.DatabaseServer.Container.ExecScriptAsync(sql3, MsSqlBuilder.SaCredentials);
            }
        });

        await Task.WhenAll(tasks);
        await Context.ContainerEnvironment.DatabaseServer.Container.GetExtendedEventWrapper().StartExtendedEvents();
    }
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