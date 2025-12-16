using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;
using Star.CrossDomainTest.Common.Teleporter.Export.Events;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class ScriptExecutor
    {
        private static readonly int CommandTimeout = 300;

        private readonly IConnectionStringProvider _connectionStringProvider;

        public event EventHandler<ScriptExecutingEventArgs>? OnScriptExecuting;
        public event EventHandler<ScriptExecutedEventArgs>? OnScriptExecuted;

        public ScriptExecutor(IConnectionStringProvider configurationStringProvider)
        {
            _connectionStringProvider = configurationStringProvider;
        }

        public async IAsyncEnumerable<TableData> ExecuteSelectScripts(string cpr, string databaseName, IEnumerable<QueryDefinition> queryDefinitions, bool includeHistory, ICollection<SystemVersionedTable> systemVersionedTables, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var connectionString = _connectionStringProvider.GetConnectionString(databaseName);

            await using SqlConnection connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = connection.BeginTransaction();

            foreach (var queryDefinition in queryDefinitions)
            {
                var tableData = await ExecuteSelectScript(connection, transaction, cpr, queryDefinition, includeHistory, cancellationToken);
                if (tableData is not null)
                {
                    yield return tableData;
                }

                if (includeHistory)
                {
                    Table? historyTable = GetHistoryTable(queryDefinition.Table, systemVersionedTables);
                    if (historyTable.HasValue)
                    {
                        var historyQueryDefinition = queryDefinition with { Table = historyTable.Value };
                        var historyTableData = await ExecuteSelectScript(connection, transaction, cpr, historyQueryDefinition, includeHistory, cancellationToken);
                        if (historyTableData is not null)
                        {
                            yield return historyTableData;
                        }
                    }
                }
            }
        }

        public async Task ExecuteDeleteScripts(string cpr, string databaseName, IEnumerable<QueryDefinition> queryDefinitions, List<Table> deleteOrder, IEnumerable<SystemVersionedTable> systemVersionedTables, CancellationToken cancellationToken)
        {
            var connectionString = _connectionStringProvider.GetConnectionString(databaseName);

            await using SqlConnection connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = connection.BeginTransaction();

            foreach (var table in deleteOrder)
            {
                foreach (var queryDefinition in queryDefinitions.Where(x => x.Table.Equals(table)))
                {
                    Table? historyTable = GetHistoryTable(table, systemVersionedTables);

                    if (historyTable.HasValue)
                    {
                        await DisableSystemVersioning(connection, transaction, queryDefinition.Table, cancellationToken);
                        var historyQueryDefinition = queryDefinition with { Table = historyTable.Value };

                        // Slet fra fact og historik
                        await ExecuteDeleteScript(connection, transaction, cpr, queryDefinition, cancellationToken);
                        await ExecuteDeleteScript(connection, transaction, cpr, historyQueryDefinition, cancellationToken);

                        await EnableSystemVersioning(connection, transaction, queryDefinition.Table, historyTable.Value, cancellationToken);
                    }
                    else
                    {
                        await ExecuteDeleteScript(connection, transaction, cpr, queryDefinition, cancellationToken);
                    }
                }
            }

            transaction.Commit();
        }

        private async Task<TableData?> ExecuteSelectScript(SqlConnection connection, SqlTransaction transaction, string cpr, QueryDefinition queryDefinition, bool includeHistory, CancellationToken cancellationToken)
        {
            await using SqlCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.Parameters.AddWithValue("Cpr", cpr);
            command.CommandTimeout = CommandTimeout;

            string sql = queryDefinition.GetScript(QueryType.Select);
            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            List<IDictionary<string, FieldValue>> rows = new();

            DateTime startTime = DateTime.Now;
            OnScriptExecuting?.Invoke(this, new ScriptExecutingEventArgs { Table = queryDefinition.Table, Query = sql });

            while (reader.Read())
            {
                var dictionary = new Dictionary<string, FieldValue>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string typeName = reader.GetDataTypeName(i);
                    Type fieldType = reader.GetFieldType(i);

                    FieldValue? fieldValue = GetFieldValue(reader, i);

                    if (fieldValue is not null)
                    {
                        dictionary.Add(reader.GetName(i), fieldValue);
                    }
                }

                rows.Add(dictionary);
            }

            OnScriptExecuted?.Invoke(this, new ScriptExecutedEventArgs { Table = queryDefinition.Table, NumberOfRows = rows.Count, Duration = DateTime.Now - startTime });

            if (rows.Count == 0)
            {
                return null;
            }

            return new TableData
            {
                Table = queryDefinition.Table,
                Rows = rows
            };
        }

        private static FieldValue? GetFieldValue(SqlDataReader reader, int index)
        {
            object value = reader.GetValue(index);
            string typeName = reader.GetDataTypeName(index);
            Type fieldType = reader.GetFieldType(index);

            if (value == DBNull.Value)
            {
                return null;
            }

            string stringValue = ValueFormatter.ToString(value, typeName);
            return new FieldValue
            {
                Value = stringValue,
                TypeName = typeName
            };
        }

        private async Task ExecuteDeleteScript(SqlConnection connection, SqlTransaction transaction, string cpr, QueryDefinition queryDefinition, CancellationToken cancellationToken)
        {
            string sql = queryDefinition.GetScript(QueryType.Delete);

            DateTime startTime = DateTime.Now;
            OnScriptExecuting?.Invoke(this, new ScriptExecutingEventArgs { Table = queryDefinition.Table, Query = sql });

            await using SqlCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.Parameters.AddWithValue("Cpr", cpr);
            command.CommandText = sql;
            command.CommandTimeout = CommandTimeout;
            int numberOfAffectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

            OnScriptExecuted?.Invoke(this, new ScriptExecutedEventArgs { Table = queryDefinition.Table, NumberOfRows = numberOfAffectedRows, Duration = DateTime.Now - startTime });
        }

        private static async Task EnableSystemVersioning(SqlConnection connection, SqlTransaction transaction, Table table, Table historyTable, CancellationToken cancellationToken)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"ALTER TABLE {table.ToStringWithBrackets()} SET(SYSTEM_VERSIONING = ON (HISTORY_TABLE = {historyTable.ToStringWithBrackets()}, DATA_CONSISTENCY_CHECK = OFF))";
            command.CommandTimeout = CommandTimeout;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private static async Task DisableSystemVersioning(SqlConnection connection, SqlTransaction transaction, Table table, CancellationToken cancellationToken)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = $"ALTER TABLE {table.ToStringWithBrackets()} SET(SYSTEM_VERSIONING = OFF)";
            command.CommandTimeout = CommandTimeout;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private static Table? GetHistoryTable(Table table, IEnumerable<SystemVersionedTable> systemVersionedTables)
        {
            var historyTable = systemVersionedTables.SingleOrDefault(s => s.FactObjectId == table.ObjectId);
            if (historyTable is null)
            {
                return null;
            }

            return table with
            {
                Name = historyTable.HistoryName,
                Schema = historyTable.HistorySchema,
                ObjectId = historyTable.HistoryObjectId
            };
        }
    }
}
