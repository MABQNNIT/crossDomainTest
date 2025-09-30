using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class TemporalTableFetcher
    {
        private readonly IConnectionStringProvider _connectionStringProvider;

        public TemporalTableFetcher(IConnectionStringProvider connectionStringProvider)
        {
            _connectionStringProvider = connectionStringProvider;
        }

        public async IAsyncEnumerable<SystemVersionedTable> GetSystemVersionedTables(string databaseName, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var connectionString = _connectionStringProvider.GetConnectionString(databaseName);

            await using SqlConnection connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using SqlCommand command = connection.CreateCommand();

            string sql = """
                SELECT  
                    t1.object_id AS FactObjectId,
                    sch1.name AS FactSchema,
                    t1.name AS FactName,
                    sch2.name AS HistorySchema,
                    t2.name AS HistoryName,
                    t2.object_id AS HistoryObjectId
                FROM sys.tables t1
                INNER JOIN sys.tables t2 
                    ON t1.history_table_id = t2.object_id
                INNER JOIN sys.schemas sch1 
                    ON t1.schema_id = sch1.schema_id
                INNER JOIN sys.schemas sch2 
                    ON t2.schema_id = sch2.schema_id
                WHERE t1.temporal_type = 2  -- 2 = system-versioned temporal table
                ORDER BY sch1.name, t1.name
                """;

            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (reader.Read())
            {
                yield return new SystemVersionedTable
                {
                    FactName = (string)reader["FactName"],
                    FactSchema = (string)reader["FactSchema"],
                    FactObjectId = (int)reader["FactObjectId"],
                    HistoryName = (string)reader["HistoryName"],
                    HistorySchema = (string)reader["HistorySchema"],
                    HistoryObjectId = (int)reader["HistoryObjectId"],
                };
            }
        }
    }
}
