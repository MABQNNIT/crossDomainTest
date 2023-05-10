using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task QueryAsync(Action<SqlCommand> commandAction)
    {
        await using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            await using (SqlCommand command = connection.CreateCommand())
            {
                commandAction(command);
            }
        }
    }

    public Task Insert(string tableName, object parameters)
    {
        Type type = parameters.GetType();
        Dictionary<string, object?> data = type.GetProperties().ToDictionary(x => x.Name, x => x.GetValue(parameters));
        return Insert(tableName, data);
    }

    public async Task Insert(string tableName, Dictionary<string, object?> parameters)
    {
        Dictionary<string, object> temp = parameters.Where(x => x.Value != null).ToDictionary(x => x.Key, x => x!.Value);

        string sql = $@"INSERT INTO {tableName} ({string.Join(",", temp.Keys.Select(x => $"[{x}]"))}) SELECT {string.Join(",", temp.Keys.Select(x => $"@{x}"))}";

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

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}