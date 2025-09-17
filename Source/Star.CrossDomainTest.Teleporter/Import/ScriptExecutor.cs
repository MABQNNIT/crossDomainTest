using System.Globalization;
using System.Transactions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Import
{
    internal class ScriptExecutor : IScriptExecutor
    {
        private readonly IConfiguration _configuration;

        public ScriptExecutor(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //private async Task AddForeignKey(SqlConnection connection, ForeignKeyRelation foreignKey, bool withCascadeDelete)
        //{
        //    string sql = $"ALTER TABLE {foreignKey.ParentTable.Bracketize()} ADD CONSTRAINT {foreignKey.ForeignKeyName} FOREIGN KEY ({foreignKey.ParentColumn}) REFERENCES {foreignKey.ReferencedTable}({foreignKey.ReferencedColumn})";
        //    if (withCascadeDelete)
        //    {
        //        sql += " ON DELETE CASCADE";
        //    }

        //    using SqlCommand command = connection.CreateCommand();
        //    command.CommandText = sql;

        //    await command.ExecuteNonQueryAsync();
        //}

        //private async Task DeleteForeignKey(SqlConnection connection, ForeignKeyRelation foreignKey)
        //{
        //    string sql = $"ALTER TABLE {foreignKey.ParentTable.Bracketize()} DROP CONSTRAINT {foreignKey.ForeignKeyName}";

        //    using SqlCommand command = connection.CreateCommand();
        //    command.CommandText = sql;

        //    await command.ExecuteNonQueryAsync();
        //}

        //private IEnumerable<ForeignKeyRelation> GetAllForeignKeys(SqlConnection connection)
        //{
        //    using var command = connection.CreateCommand();

        //    command.CommandText =
        //        """
        //        SELECT 
        //            fk.name AS ForeignKeyName,    
        //            schema_Name(tp.schema_id) + '.' + tp.name AS ParentTable,
        //            cp.name AS ParentColumn,
        //        	schema_Name(tr.schema_id) + '.' + tr.name AS ReferencedTable,
        //            cr.name AS ReferencedColumn,
        //            fk.delete_referential_action_desc AS OnDelete,
        //            fk.update_referential_action_desc AS OnUpdate
        //        FROM sys.foreign_keys fk
        //        JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
        //        JOIN sys.tables tp ON fkc.parent_object_id = tp.object_id
        //        JOIN sys.columns cp ON fkc.parent_object_id = cp.object_id AND fkc.parent_column_id = cp.column_id
        //        JOIN sys.tables tr ON fkc.referenced_object_id = tr.object_id
        //        JOIN sys.columns cr ON fkc.referenced_object_id = cr.object_id AND fkc.referenced_column_id = cr.column_id
        //        """;

        //    using var reader = command.ExecuteReader();
        //    while (reader.Read())
        //    {
        //        yield return new ForeignKeyRelation
        //        {
        //            ForeignKeyName = (string)reader["ForeignKeyName"],
        //            ParentTable = (string)reader["ParentTable"],
        //            ParentColumn = (string)reader["ParentColumn"],
        //            ReferencedTable = (string)reader["ReferencedTable"],
        //            ReferencedColumn = (string)reader["ReferencedColumn"]
        //        };
        //    }
        //}

        public async Task Run(IEnumerable<TableData> allTables, IEnumerable<string> tableSortOrder, string databaseName)
        {
            using TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            string connectionString = _configuration.GetConnectionString(databaseName) ?? throw new InvalidOperationException("ConnectionString not found");

            await using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            var primaryKeys = await GetPrimaryKeys(connection);

            var tablesWithSystemVersioning = await DisableSystemVersioning(connection, allTables);

            foreach (string tableName in tableSortOrder)
            {
                IEnumerable<TableData> tableDataList = allTables.Where(x => x.Table.ToString() == tableName);

                foreach (TableData tableData in tableDataList)
                {
                    bool hasIdentityColumn = await HasIdentityColumn(connection, tableData.Table);

                    if (hasIdentityColumn)
                    {
                        await ExecuteCommand(connection, $"SET IDENTITY_INSERT {tableData.Table.ToString().Bracketize()} ON");
                    }

                    await InsertData(connection, tableData, primaryKeys);

                    if (hasIdentityColumn)
                    {
                        await ExecuteCommand(connection, $"SET IDENTITY_INSERT {tableData.Table.ToString().Bracketize()} OFF");
                    }
                }
            }


            await EnableSystemVersioning(connection, tablesWithSystemVersioning);

            transaction.Complete();
        }

        private async Task<bool> DoesRowAlreadyExist(SqlConnection connection, Table table, IDictionary<string, FieldValue> row, Dictionary<string, IList<string>> allPrimaryKeys)
        {
            if (allPrimaryKeys.ContainsKey(table.ToString()))
            {
                var primaryKeys = allPrimaryKeys[table.ToString()];
                string sql = $"SELECT 1 FROM {table.ToString().Bracketize()} WHERE {string.Join(" AND ", primaryKeys.Select(x => $"[{x}] = '{row[x].Value}'"))}";

                await using var command = connection.CreateCommand();
                command.CommandText = sql;
                await using var reader = await command.ExecuteReaderAsync();
                return reader.Read();
            }

            return false;
        }

        private async Task InsertData(SqlConnection connection, TableData tableData, Dictionary<string, IList<string>> primaryKeys)
        {
            foreach (var row in tableData.Rows)
            {
                if (await DoesRowAlreadyExist(connection, tableData.Table, row, primaryKeys))
                {
                    Console.WriteLine($"Row already exists. Table: {tableData.Table.ToString()}. Values: {string.Join(", ", row.Values)}");
                    continue;
                }

                await using SqlCommand command = connection.CreateCommand();

                string sql = $"INSERT INTO {tableData.Table.ToString().Bracketize()} ({string.Join(", ", row.Keys.Select(x => x.Bracketize()))}) SELECT {string.Join(", ", row.Keys.Select(x => $"@{x}"))}";

                foreach (KeyValuePair<string, FieldValue> pair in row)
                {
                    object value = ValueParser.Parse(pair.Value.Value, pair.Value.TypeName);
                    command.Parameters.AddWithValue(pair.Key, pair.Value.Value);
                }

                //command.Parameters.Add(new SqlParameter(SqlDbType.DateTime2))

                await Console.Out.WriteLineAsync(tableData.Table.ToString());

                //string sql = $"INSERT INTO {tableData.Table.ToString().Bracketize()} ({string.Join(", ", tableData.Values.Keys.Select(x => x.Bracketize()))}) SELECT {string.Join(", ", tableData.Values.Values.Select(FormatValue))}";

                command.CommandText = sql;

                await command.ExecuteNonQueryAsync();
            }
        }

        private static async Task EnableSystemVersioning(SqlConnection connection, IEnumerable<string> tableNames)
        {
            foreach (var tableName in tableNames)
            {
                await ExecuteCommand(connection, $"ALTER TABLE {tableName.Bracketize()} ADD PERIOD FOR SYSTEM_TIME (RowValidFromUtc, RowValidToUtc)");
                await ExecuteCommand(connection, $"ALTER TABLE {tableName.Bracketize()} SET(SYSTEM_VERSIONING = ON (HISTORY_TABLE = {(tableName + "History").Bracketize()}, DATA_CONSISTENCY_CHECK = OFF))");
            }
        }

        //private static async Task DisableIdentityInsert(SqlConnection connection, IEnumerable<string> tableNames)
        //{
        //    foreach (var tableName in tableNames)
        //    {
        //        if (await HasIdentityColumn(connection, tableName))
        //        {
        //            await ExecuteCommand(connection, $"SET IDENTITY_INSERT {tableName.Bracketize()} OFF");
        //        }
        //    }
        //}

        //private static async Task EnableIdentityInsert(SqlConnection connection, IEnumerable<string> tableNames)
        //{
        //    foreach (var tableName in tableNames)
        //    {
        //        if (await HasIdentityColumn(connection, tableName))
        //        {
        //            await ExecuteCommand(connection, $"SET IDENTITY_INSERT {tableName.Bracketize()} ON");
        //        }
        //    }
        //}

        //private static string FormatValue(string input)
        //{
        //    return $"'{input}'";
        //}

        private static async Task<IEnumerable<string>> DisableSystemVersioning(SqlConnection connection, IEnumerable<TableData> tables)
        {
            var list1 = tables.Select(x => x.Table.ToString()).Where(x => x.EndsWith("History")).Select(x => x.Remove(x.Length - "History".Length)).ToList();
            var list2 = tables.Select(x => x.Table.ToString()).Where(x => !x.EndsWith("History")).ToList();
            var uniqueTableNames = list1.Union(list2).Distinct().ToList();

            List<string> tablesWithSystemVersioning = new List<string>();
            foreach (var tableName in uniqueTableNames)
            {
                if (await IsSystemVersioned(connection, tableName))
                {
                    await ExecuteCommand(connection, $"ALTER TABLE {tableName.Bracketize()} SET (SYSTEM_VERSIONING = OFF)");
                    await ExecuteCommand(connection, $"ALTER TABLE {tableName.Bracketize()} DROP PERIOD FOR SYSTEM_TIME");
                    tablesWithSystemVersioning.Add(tableName);
                }
            }
            return tablesWithSystemVersioning;
        }

        private static async Task ExecuteCommand(SqlConnection connection, string sql, params SqlParameter[] parameters)
        {
            await using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);

                await command.ExecuteNonQueryAsync();
            }
        }

        private static async Task<bool> IsSystemVersioned(SqlConnection connection, string tableName)
        {
            string sql = $"SELECT CAST(temporal_type AS INT) FROM sys.tables WHERE object_id = OBJECT_ID('{tableName}', 'u')";

            await using (var command = new SqlCommand(sql, connection))
            {
                int temporalType = (int)await command.ExecuteScalarAsync();
                return temporalType == 2;
            }
        }

        private static async Task<bool> HasIdentityColumn(SqlConnection connection, Table table)
        {
            string sql = $"select 1 FROM sys.columns c join sys.tables t on t.object_id = c.object_id WHERE SCHEMA_NAME(t.schema_id) + '.' + t.name = '{table.ToString()}' AND c.is_identity = 1";

            await using (var command = new SqlCommand(sql, connection))
            {
                await using var reader = await command.ExecuteReaderAsync();
                return reader.Read();
            }
        }

        private static async Task<Dictionary<string, IList<string>>> GetPrimaryKeys(SqlConnection connection)
        {
            string sql = """
                SELECT schema_name(t.schema_id) + '.' + t.name AS TableName, c.name AS PrimaryKey
                FROM sys.tables t
                JOIN sys.indexes i ON t.object_id = i.object_id
                JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
                JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
                WHERE i.is_primary_key = 1
                """;

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            Dictionary<string, IList<string>> result = new Dictionary<string, IList<string>>();

            while (reader.Read())
            {
                string table = (string)reader["TableName"];
                string primaryKey = (string)reader["PrimaryKey"];

                if (!result.ContainsKey(table))
                {
                    result.Add(table, new List<string>());
                }
                result[table].Add(primaryKey);
            }

            foreach (KeyValuePair<string, IList<string>> keyValuePair in result.ToList())
            {
                string key = keyValuePair.Key + "History";
                if (!result.ContainsKey(key))
                {
                    result.Add(key, keyValuePair.Value);
                }
            }

            return result;
        }
    }

    internal class ValueParser
    {
        public static object Parse(string input, string sqlTypeName)
        {
            //if (input == null) return DBNull.Value;
            var culture = System.Globalization.CultureInfo.InvariantCulture;

            switch (sqlTypeName.ToLowerInvariant())
            {
                // --- Heltal ---
                case "int": return int.Parse(input, culture);
                case "bigint": return long.Parse(input, culture);
                case "smallint": return short.Parse(input, culture);
                case "tinyint": return byte.Parse(input, culture);

                // --- Bool ---
                case "bit": return (input == "1" || input.Equals("true", StringComparison.OrdinalIgnoreCase));

                // --- Decimale tal ---
                case "decimal":
                case "numeric":
                case "money":
                case "smallmoney": return decimal.Parse(input, culture);

                // --- Flydende tal ---
                case "float": return double.Parse(input, culture);  // SQL float ~ double
                case "real": return float.Parse(input, culture);   // SQL real ~ float

                // --- GUID ---
                case "uniqueidentifier": return Guid.Parse(input);

                // --- Datoer/tid ---
                case "date":
                case "datetime":
                case "datetime2":
                    // Bruger RoundtripKind for at bevare UTC/Local/Unspecified korrekt
                    return DateTime.Parse(input, culture, DateTimeStyles.RoundtripKind);

                case "datetimeoffset":
                    return DateTimeOffset.Parse(input, culture, DateTimeStyles.RoundtripKind);

                case "smalldatetime":
                    // Kan nøjes med minutpræcision
                    return DateTime.Parse(input, culture, DateTimeStyles.RoundtripKind);

                case "time":
                    return TimeSpan.Parse(input, culture);

                // --- Binær ---
                case "binary":
                case "varbinary":
                case "image":
                    return Convert.FromBase64String(input);

                // --- Tekst/XML ---
                case "xml":
                case "ntext":
                case "text":
                case "nvarchar":
                case "varchar":
                default:
                    return input;
            }
        }
    }
}
