using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Task Insert(string tableName, object parameters)
        {
            Dictionary<string, object?> data = ConvertObjectToDictionary(parameters);
            return Insert(tableName, data);
        }

        public async Task Insert(string tableName, Dictionary<string, object?> parameters)
        {
            parameters.RemoveAll(x => x.Value == null);

            string sql = $@"INSERT INTO {tableName} ({string.Join(",", parameters.Keys.Select(x => $"[{x}]"))}) SELECT {string.Join(",", parameters.Keys.Select(x => $"@{x}"))}";

            await using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                await using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    foreach (var parameter in parameters)
                    {
                        command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    }

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<T> SelectSingle<T>(string tableName, object whereClauses, Func<IDataRecord, T> mapRecord)
        {
            Dictionary<string, object?> data = ConvertObjectToDictionary(whereClauses);
            var collection = await Select(tableName, data, mapRecord);
            return collection.Single();
        }

        public Task<IEnumerable<T>> Read<T>(string query, object parameters, Func<IDataRecord, T> mapRecord)
        {
            Dictionary<string, object?> data = ConvertObjectToDictionary(parameters);
            return Read(query, data, mapRecord);
        }

        public async Task<T> ReadSingle<T>(string query, object parameters, Func<IDataRecord, T> mapRecord)
        {
            IEnumerable<T> collection = await Read(query, parameters, mapRecord);
            return collection.Single();
        }

        public async Task<IEnumerable<T>> Read<T>(string query, Dictionary<string, object?> data, Func<IDataRecord, T> mapRecord)
        {
            await using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                await using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;

                    foreach (var parameter in data)
                    {
                        command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    }

                    List<T> output = new List<T>();
                    var reader = await command.ExecuteReaderAsync();
                    while (reader.Read())
                    {
                        output.Add(mapRecord(reader));
                    }

                    return output;
                }
            }
        }

        public Task<IEnumerable<T>> Select<T>(string tableName, object whereClauses, Func<IDataRecord, T> mapRecord)
        {
            Dictionary<string, object?> data = ConvertObjectToDictionary(whereClauses);
            return Select(tableName, data, mapRecord);
        }

        public async Task<IEnumerable<T>> Select<T>(string tableName, Dictionary<string, object?> whereClauses, Func<IDataRecord, T> mapRecord)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine($"SELECT * FROM {tableName}");

            if (whereClauses.Any())
            {
                builder.Append("WHERE ");
                builder.AppendLine(string.Join("AND", whereClauses.Select(x => $"[{x.Key}] = @{x.Key}")));
            }

            string sql = builder.ToString();

            await using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                await using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = sql;

                    foreach (var parameter in whereClauses)
                    {
                        command.Parameters.AddWithValue(parameter.Key, parameter.Value);
                    }

                    List<T> output = new List<T>();
                    var reader = await command.ExecuteReaderAsync();
                    while (reader.Read())
                    {
                        output.Add(mapRecord(reader));
                    }

                    return output;
                }
            }
        }

        private static Dictionary<string, object?> ConvertObjectToDictionary(object parameters)
        {
            Type type = parameters.GetType();
            Dictionary<string, object?> data = type.GetProperties().ToDictionary(x => x.Name, x => x.GetValue(parameters));
            return data;
        }
    }
}