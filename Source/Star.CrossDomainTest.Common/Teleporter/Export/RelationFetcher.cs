using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using System.Runtime.CompilerServices;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class RelationFetcher
    {
        private readonly IConnectionStringProvider _connectionStringProvider;

        public RelationFetcher(IConnectionStringProvider connectionStringProvider)
        {
            _connectionStringProvider = connectionStringProvider;
        }

        public async IAsyncEnumerable<ForeignKeyRelation> Fetch(string databaseName, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var connectionString = _connectionStringProvider.GetConnectionString(databaseName);

            await using SqlConnection connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using SqlCommand command = connection.CreateCommand();

            string sql = """
                SELECT 
                    fk.name AS ForeignKeyName,	
                    SCHEMA_NAME(tp.schema_id) AS ParentSchemaName,
                	tp.name AS ParentTableName,
                	tp.object_id AS ParentTableObjectId,
                    cp.name AS ParentColumn,
                    SCHEMA_NAME(tr.schema_id) as ReferencingSchemaName,
                	tr.name AS ReferencingTableName,
                	tr.object_id AS ReferencingTableObjectId,
                    cr.name AS ReferencingColumn
                FROM sys.foreign_keys fk
                JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                JOIN sys.tables tp ON fk.referenced_object_id = tp.object_id
                JOIN sys.columns cp ON fkc.referenced_column_id = cp.column_id AND tp.object_id = cp.object_id
                JOIN sys.tables tr ON fk.parent_object_id = tr.object_id
                JOIN sys.columns cr ON fkc.parent_column_id = cr.column_id AND tr.object_id = cr.object_id
                ORDER BY tp.name
                """;

            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (reader.Read())
            {
                yield return new ForeignKeyRelation
                {
                    ForeignKeyName = (string)reader["ForeignKeyName"],
                    ParentTable = new Table
                    {
                        Name = (string)reader["ParentTableName"],
                        Schema = (string)reader["ParentSchemaName"],
                        ObjectId = (int)reader["ParentTableObjectId"],
                    },
                    ParentColumn = (string)reader["ParentColumn"],
                    ReferencingTable = new Table
                    {
                        Name = (string)reader["ReferencingTableName"],
                        Schema = (string)reader["ReferencingSchemaName"],
                        ObjectId = (int)reader["ReferencingTableObjectId"],
                    },
                    ReferencingColumn = (string)reader["ReferencingColumn"]
                };
            }
        }
    }
}
