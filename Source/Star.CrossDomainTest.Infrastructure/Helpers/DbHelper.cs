using Microsoft.Data.SqlClient;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task ExecuteSqlCommandAsync(Func<SqlCommand, Task> commandAction)
    {
        await using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            await using (SqlCommand command = connection.CreateCommand())
            {
                await commandAction(command);
            }
        }
    }

    public async Task<int> Insert(string tableName, object parameters, string identityColumn)
    {
        return await InsertPrivate(tableName, parameters, identityColumn);
    }

    public async Task Insert(string tableName, object parameters)
    {
        await InsertPrivate(tableName, parameters, null);
    }

    private Task<int> InsertPrivate(string tableName, object parameters, string? identityColumn)
    {
        Type type = parameters.GetType();
        Dictionary<string, object?> data = type.GetProperties().ToDictionary(x => x.Name, x => x.GetValue(parameters));
        return InsertPrivate(tableName, data, identityColumn);
    }

    private async Task<int> InsertPrivate(string tableName, Dictionary<string, object?> parameters, string? identityColumn = null)
    {
        Dictionary<string, object> temp = parameters.Where(x => x.Value != null).ToDictionary(x => x.Key, x => x!.Value!);

        string formattedTableName = FormatTableName(tableName);
        string sql = $@"INSERT INTO {formattedTableName} ({string.Join(",", temp.Keys.Select(x => $"[{x}]"))}) SELECT {string.Join(",", temp.Keys.Select(x => $"@{x}"))};";

        if (identityColumn != null)
        {
            sql += "SELECT cast(SCOPE_IDENTITY() as int)";
        }

        await using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            await using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;

                foreach (var parameter in temp)
                {
                    command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }

                if (identityColumn == null)
                {
                    await command.ExecuteNonQueryAsync();
                    return 0;
                }
                else
                {
                    int? value = await command!.ExecuteScalarAsync()! as int?;
                    return value ?? throw new ApplicationException("No identity value returned");
                }
            }
        }
    }

    private string FormatTableName(string tableName)
    {
        return string.Join(".", tableName.Split('.').Select(x => $"[{x}]"));
    }

    public Task ExecuteSqlAsync(string sql)
    {
        return ExecuteSqlCommandAsync(async command =>
        {
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        });
    }
}