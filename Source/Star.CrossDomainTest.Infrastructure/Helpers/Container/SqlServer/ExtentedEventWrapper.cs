using Microsoft.Data.SqlClient;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

/// <summary>
/// This class wraps sql server extented events which can record all sql calls for further inspection. There are many configuration options.
/// https://learn.microsoft.com/en-us/sql/relational-databases/extended-events/extended-events?view=sql-server-ver16
/// </summary>
internal class ExtentedEventWrapper : IExtentedEventWrapper
{
    private readonly DbHelper _dbHelper;

    public ExtentedEventWrapper(MsSqlContainer container)
    {
        ushort port = container.GetMappedPublicPort(1433);
        string conString = $"Server=localhost,{port};Database=master; User Id={MsSqlBuilder.SaCredentials.UserName}; Password={MsSqlBuilder.SaCredentials.Password};Trusted_Connection=False;TrustServerCertificate=true;Application Name={MsSqlBuilder.ApplicationName}";
        _dbHelper = new DbHelper(conString);
    }

    public async Task StartExtentedEvents()
    {
        string sql = """
                     CREATE EVENT SESSION [CrossDomainTest_Session] ON SERVER
                         ADD EVENT sqlserver.sql_statement_completed (
                             ACTION(
                                 sqlserver.sql_text, 
                                 sqlserver.database_name, 
                                 sqlserver.client_app_name, 
                                 sqlserver.username,
                                 sqlserver.tsql_stack   -- Tilføjet for at fange parameterværdier
                             )
                         ),
                         ADD EVENT sqlserver.rpc_completed (
                             ACTION(
                                 sqlserver.sql_text, 
                                 sqlserver.database_name, 
                                 sqlserver.client_app_name, 
                                 sqlserver.username,
                                 sqlserver.tsql_stack   -- Tilføjet for at fange parameterværdier
                             )
                         )
                         ADD TARGET package0.event_file(SET filename=N'CrossDomainTest.xel', max_file_size=(5), max_rollover_files=(5))
                     WITH (STARTUP_STATE=OFF);
                     
                     """;

        await _dbHelper.ExecuteSqlAsync(sql);

        string sql2 = "ALTER EVENT SESSION [CrossDomainTest_Session] ON SERVER STATE=START";
        await _dbHelper.ExecuteSqlAsync(sql2);

    }

    public async Task StopExtentedEvents()
    {
        string sql = "ALTER EVENT SESSION[CrossDomainTest_Session] ON SERVER STATE = STOP;";

        await _dbHelper.ExecuteSqlAsync(sql);
    }

    public async Task<IReadOnlyCollection<ExtentedEventItem>> GetExtendedEvents(Func<ExtentedEventItem, bool> filter)
    {
        string sql = $"""
                      WITH EventDataCTE AS 
                      ( 
                          SELECT
                              event_data.value('(event/@name)[1]', 'varchar(255)') AS event_name,
                              event_data.value('(event/@timestamp)[1]', 'datetime2') AS [timestamp],
                              event_data.value('(event/data[@name="duration"]/value)[1]', 'bigint') AS [durationInMs],
                              --event_data.value('(event/action[@name="sql_text"]/value)[1]', 'nvarchar(max)') AS [sql_text], --This contains the sql pattern with out parameters
                              event_data.value('(event/action[@name="database_name"]/value)[1]', 'nvarchar(128)') AS [database_name],
                              event_data.value('(event/data[@name="statement"]/value)[1]', 'nvarchar(max)') AS [parameter_values_and_sql] 
                          FROM
                              (SELECT
                                  CONVERT(XML, event_data) AS event_data
                              FROM
                                  sys.fn_xe_file_target_read_file('CrossDomainTest*.xel', NULL, NULL, NULL)
                              ) AS events
                          WHERE
                              event_data.value('(event/action[@name="client_app_name"]/value)[1]', 'nvarchar(128)') = '{MsSqlBuilder.ApplicationName}'
                      )
                      SELECT * 
                      FROM EventDataCTE
                      """;

        List<ExtentedEventItem> items = new List<ExtentedEventItem>();
        await _dbHelper.ExecuteSqlCommandAsync(async command =>
        {
            command.CommandText = sql;
            await using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var eventName = reader.GetString(reader.GetOrdinal("event_name"));
                    var timestamp = reader.GetDateTime(reader.GetOrdinal("timestamp"));
                    var durationInMs = reader.GetInt64(reader.GetOrdinal("durationInMs"));
                    var sqlText = reader.IsDBNull(reader.GetOrdinal("parameter_values_and_sql"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("parameter_values_and_sql"));
                    var databaseName = reader.GetString(reader.GetOrdinal("database_name"));

                    var item = new ExtentedEventItem(eventName, timestamp, durationInMs, sqlText, databaseName);
                    if (filter(item))
                    {
                        items.Add(item);
                    }
                }
            }
        });

        return items.AsReadOnly();
    }
}
