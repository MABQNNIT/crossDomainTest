using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Common.PersonaProviderLogic;
using Star.CrossDomainTest.Common.Teleporter.Export;
using Star.Foundation.DataAccess.Abstractions.Metadata;
using Star.Foundation.DataAccess.Metadata;
using System.Text.Json;

namespace Star.CrossDomainTest.Common.DataAccess
{
    internal class SyntheticPersonStorage : ISyntheticPersonStorage
    {
        private readonly string _connectionString;

        public SyntheticPersonStorage(IConnectionStringProvider connectionStringProvider)
        {
            _connectionString = connectionStringProvider.GetConnectionString("StarTools");
        }

        public SyntheticPersonStorage(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task CreatePerson(SyntheticPerson person, CancellationToken cancellationToken)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlCommand command = connection.CreateCommand();

            string metadataJson = person.CreatedBy.ToMetadataJson(Guid.NewGuid(), person.CreatedDateTime, person.CreatedDateTime, null);
            string instructionsJson = JsonSerializer.Serialize(person.BuilderInstructions);

            command.CommandText = "INSERT INTO xdt.SyntheticPerson (CivilRegistrationIdentifier, Instructions, ExpiryDateTime, CreatedDateTime, UpdatedDateTime, ExternalVersionIdentifier, MetadataJson) SELECT @CivilRegistrationIdentifier, @Instructions, @ExpiryDateTime, @CreatedDateTime, @UpdatedDateTime, @ExternalVersionIdentifier, @MetadataJson";
            command.Parameters.AddWithValue("CivilRegistrationIdentifier", person.CivilRegistrationIdentifier);
            command.Parameters.AddWithValue("Instructions", instructionsJson);
            command.Parameters.Add(new SqlParameter("ExpiryDateTime", person.ExpiryDateTime) { DbType = System.Data.DbType.DateTime2 });
            command.Parameters.Add(new SqlParameter("CreatedDateTime", person.CreatedDateTime) { DbType = System.Data.DbType.DateTime2 });
            command.Parameters.Add(new SqlParameter("UpdatedDateTime", person.CreatedDateTime) { DbType = System.Data.DbType.DateTime2 });
            command.Parameters.AddWithValue("ExternalVersionIdentifier", Guid.NewGuid());
            command.Parameters.AddWithValue("MetadataJson", metadataJson);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        public async IAsyncEnumerable<SyntheticPerson> GetAllPersons(CancellationToken cancellationToken)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = "SELECT CivilRegistrationIdentifier, Instructions, CreatedDateTime, ExpiryDateTime, MetadataJson FROM xdt.SyntheticPerson";

            using var reader = command.ExecuteReader();

            while (await reader.ReadAsync(cancellationToken))
            {
                yield return Map(reader);
            }
        }

        public async Task<SyntheticPerson?> GetPerson(string civilRegistrationIdentifier, CancellationToken cancellationToken)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = "SELECT CivilRegistrationIdentifier, Instructions, CreatedDateTime, ExpiryDateTime, MetadataJson FROM xdt.SyntheticPerson WHERE CivilRegistrationIdentifier = @CivilRegistrationIdentifier";
            command.Parameters.AddWithValue("CivilRegistrationIdentifier", civilRegistrationIdentifier);

            using var reader = command.ExecuteReader();

            if (await reader.ReadAsync(cancellationToken))
            {
                return Map(reader);
            }
            else
            {
                return null;
            }
        }

        public async Task DeletePerson(string civilRegistrationIdentifier, CancellationToken cancellationToken)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlCommand command = connection.CreateCommand();

            command.CommandText = "DELETE FROM xdt.SyntheticPerson WHERE CivilRegistrationIdentifier = @CivilRegistrationIdentifier";
            command.Parameters.AddWithValue("CivilRegistrationIdentifier", civilRegistrationIdentifier);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private static SyntheticPerson Map(SqlDataReader reader)
        {
            string metadataJson = (string)reader["MetadataJson"];
            string instructionsJson = (string)reader["Instructions"];
            return new SyntheticPerson
            {
                CivilRegistrationIdentifier = (string)reader["CivilRegistrationIdentifier"],
                CreatedDateTime = (DateTime)reader["CreatedDateTime"],
                ExpiryDateTime = (DateTime)reader["ExpiryDateTime"],
                CreatedBy = metadataJson.ToFullyPopulatedMetadata().ToSecurityContext(),
                BuilderInstructions = JsonSerializer.Deserialize<IEnumerable<BuilderInstruction>>(instructionsJson) ?? throw new InvalidOperationException("Failed to deserialize BuilderInstructions")
            };
        }
    }
}
