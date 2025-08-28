using Microsoft.Data.SqlClient;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

public class MedlemskabstilknytningTestPersonCreator : IMedlemskabstilknytningTestPersonCreator
{
    private readonly string _connectionString;
    private int? _jobCenterCode = null;
    private int _personStatusId = 1;
    private readonly List<UnemploymentFundMembership> _unemploymentFundMemberships = new List<UnemploymentFundMembership>();
    private readonly List<ExternalOperatorRun> _externalOperatorRuns = new List<ExternalOperatorRun>();

    public MedlemskabstilknytningTestPersonCreator(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IMedlemskabstilknytningTestPersonCreator WithJobCenter(int jobCenterCode)
    {
        _jobCenterCode = jobCenterCode;
        return this;
    }

    public IMedlemskabstilknytningTestPersonCreator WithUnemploymentFund(string code, DateTime startDate, DateTime? endDate)
    {
        _unemploymentFundMemberships.Add(new UnemploymentFundMembership(code, startDate, endDate));
        return this;
    }

    public IMedlemskabstilknytningTestPersonCreator WithExternalOperator(string jobCenterCode, DateTime? startDate, DateTime? endDate, string cvr)
    {
        _externalOperatorRuns.Add(new ExternalOperatorRun(jobCenterCode, startDate ?? DateTime.Today.AddDays(-1), endDate ?? DateTime.Today.AddDays(771), cvr));
        return this;
    }

    public async Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            int personId = await AddPerson(connection);

            await AddCivilRegistrationIdentifierArchive(testPerson, connection, personId);

            if (_jobCenterCode is not null)
            {
                await AddJobCenter(connection, personId);
            }

            foreach (var run in _externalOperatorRuns)
            {
                await AddExternalOperatorRun(connection, personId, run);
            }

            foreach (var membership in _unemploymentFundMemberships)
            {
                await AddUnemploymentFundMembership(connection, personId, membership);
            }
        }
    }

    public Task<bool> PersonExists(string civilRegistrationIdentifier)
    {
        return Task.FromResult(false);
    }

    private static async Task AddUnemploymentFundMembership(SqlConnection connection, int personId, UnemploymentFundMembership membership)
    {
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [UnemploymentFundMembershipPeriod] ([PersonId], [UnemploymentFundCode], [MembershipStartDate], [MembershipEndDate], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])\r\nSELECT @PersonId, @UnemploymentFundCode, @MembershipStartDate, @MembershipEndDate, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}'";

            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("UnemploymentFundCode", membership.Code);
            command.Parameters.AddWithValue("MembershipStartDate", membership.StartDate);
            if (membership.EndDate.HasValue)
            {
                command.Parameters.AddWithValue("MembershipEndDate", membership.EndDate);
            }
            else
            {
                command.Parameters.AddWithValue("MembershipEndDate", DBNull.Value);
            }

            await command.ExecuteNonQueryAsync();
        }
    }

    private static async Task AddExternalOperatorRun(SqlConnection connection, int personId, ExternalOperatorRun run)
    {
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [ExternalOperatorAccessWindow] ([PersonId], [JobcenterCode], [CvrNumberIdentifier], [StartDate], [EndDate], [ExternalOperatorReferralIdentifier], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])\r\nSELECT @PersonId, @JobCenterCode, @Cvr, @StartDate, @EndDate, @ExternalOperatorReferralIdentifier, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}'";

            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("JobCenterCode", run.JobCenterCode);
            command.Parameters.AddWithValue("Cvr", run.Cvr);
            command.Parameters.AddWithValue("StartDate", run.StartDate);
            command.Parameters.AddWithValue("EndDate", run.EndDate);
            command.Parameters.AddWithValue("ExternalOperatorReferralIdentifier", Guid.NewGuid());

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task AddJobCenter(SqlConnection connection, int personId)
    {
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [dbo].[JobcenterMunicipalityAuthorities](\r\n[PersonId], [JobcenterCode], [MunicipalityCode], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson])\r\nSELECT @PersonId, @JobCenterCode, @MunicipalityCode, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}'";

            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("JobCenterCode", _jobCenterCode.Value);
            command.Parameters.AddWithValue("MunicipalityCode", _jobCenterCode.Value % 100); //TODO: Fix MunicipalityCode later

            await command.ExecuteNonQueryAsync();
        }
    }

    private static async Task<int> AddPerson(SqlConnection connection)
    {
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO Person ([CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson]) \r\nSELECT GETDATE(), GETDATE(), NEWID(), '{\"version\":0}'\r\nSELECT CAST(SCOPE_IDENTITY() AS int) AS PersonId";

            using var reader = await command.ExecuteReaderAsync();
            reader.Read();
            return (int)reader["PersonId"];
        }
    }

    private async Task AddCivilRegistrationIdentifierArchive(IBuilderInput testPerson, SqlConnection connection, int personId)
    {
        using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [CivilRegistrationIdentifierArchive] ([CivilRegistrationIdentifier],[PersonId],[PersonStatus],[CreatedDateTime],[UpdatedDateTime],[ExternalVersionIdentifier],[MetadataJson])\r\nSELECT @Cpr, @PersonId, @PersonStatusId, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}'";
            command.Parameters.AddWithValue("Cpr", testPerson.CivilRegistrationIdentifier);
            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("PersonStatusId", _personStatusId);

            using var reader = await command.ExecuteReaderAsync();
            reader.Read();
        }
    }

    private record UnemploymentFundMembership(string Code, DateTime StartDate, DateTime? EndDate);

    private record ExternalOperatorRun(string JobCenterCode, DateTime StartDate, DateTime EndDate, string Cvr);
}