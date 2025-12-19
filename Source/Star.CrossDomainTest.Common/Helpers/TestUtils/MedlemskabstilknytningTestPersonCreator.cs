using Microsoft.Data.SqlClient;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.Helpers.TestUtils;

public class MedlemskabstilknytningTestPersonCreator : IMedlemskabstilknytningTestPersonCreator
{
    private readonly string _connectionString;
    private int? _jobCenterCode = null;
    private readonly int _personStatusId = 1;
    private readonly List<UnemploymentFundMembership> _unemploymentFundMemberships = new();
    private readonly List<ExternalOperatorRun> _externalOperatorRuns = new();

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

    public async Task Create(IBuilderInput testPerson, CancellationToken cancellationToken, ISecurityContext? securityContext = null)
    {
        await using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync(cancellationToken);
            int personId = await AddPerson(connection);

            await AddCivilRegistrationIdentifierArchive(testPerson, connection, personId);

            if (_jobCenterCode is not null)
            {
                await AddJobCenter(connection, personId, cancellationToken);
            }

            foreach (var run in _externalOperatorRuns)
            {
                await AddExternalOperatorRun(connection, personId, run, cancellationToken);
            }

            foreach (var membership in _unemploymentFundMemberships)
            {
                await AddUnemploymentFundMembership(connection, personId, membership, cancellationToken);
            }
        }
    }

    public Task<bool> PersonExists(string civilRegistrationIdentifier)
    {
        return Task.FromResult(false);
    }

    private static async Task AddUnemploymentFundMembership(SqlConnection connection, int personId, UnemploymentFundMembership membership, CancellationToken cancellationToken)
    {
        await using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [UnemploymentFundMembershipPeriod] ([PersonId], [UnemploymentFundCode], [MembershipStartDate], [MembershipEndDate], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson], [RowValidFromUtc], [RowValidToUtc])\r\nSELECT @PersonId, @UnemploymentFundCode, @MembershipStartDate, @MembershipEndDate, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}', GETDATE(), '9999-12-31 23:59:59.997'";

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

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task AddExternalOperatorRun(SqlConnection connection, int personId, ExternalOperatorRun run, CancellationToken cancellationToken)
    {
        await using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [ExternalOperatorAccessWindow] ([PersonId], [JobcenterCode], [CvrNumberIdentifier], [StartDate], [EndDate], [ExternalOperatorReferralIdentifier], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson], [RowValidFromUtc], [RowValidToUtc])\r\nSELECT @PersonId, @JobCenterCode, @Cvr, @StartDate, @EndDate, @ExternalOperatorReferralIdentifier, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}', GETDATE(), '9999-12-31 23:59:59.997'";

            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("JobCenterCode", run.JobCenterCode);
            command.Parameters.AddWithValue("Cvr", run.Cvr);
            command.Parameters.AddWithValue("StartDate", run.StartDate);
            command.Parameters.AddWithValue("EndDate", run.EndDate);
            command.Parameters.AddWithValue("ExternalOperatorReferralIdentifier", Guid.NewGuid());

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task AddJobCenter(SqlConnection connection, int personId, CancellationToken cancellationToken)
    {
        await using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [dbo].[JobcenterMunicipalityAuthorities](\r\n[PersonId], [JobcenterCode], [MunicipalityCode], [CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson], [RowValidFromUtc], [RowValidToUtc])\r\nSELECT @PersonId, @JobCenterCode, @MunicipalityCode, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}', GETDATE(), '9999-12-31 23:59:59.997'";

            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("JobCenterCode", _jobCenterCode.Value);
            command.Parameters.AddWithValue("MunicipalityCode", _jobCenterCode.Value % 100); //TODO: Fix MunicipalityCode later

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<int> AddPerson(SqlConnection connection)
    {
        await using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO Person ([CreatedDateTime], [UpdatedDateTime], [ExternalVersionIdentifier], [MetadataJson], [RowValidFromUtc], [RowValidToUtc]) \r\nSELECT GETDATE(), GETDATE(), NEWID(), '{\"version\":0}', GETDATE(), '9999-12-31 23:59:59.997'\r\nSELECT CAST(SCOPE_IDENTITY() AS int) AS PersonId";

            await using var reader = await command.ExecuteReaderAsync();
            reader.Read();
            return (int)reader["PersonId"];
        }
    }

    private async Task AddCivilRegistrationIdentifierArchive(IBuilderInput testPerson, SqlConnection connection, int personId)
    {
        await using (SqlCommand command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO [CivilRegistrationIdentifierArchive] ([CivilRegistrationIdentifier],[PersonId],[PersonStatus],[CreatedDateTime],[UpdatedDateTime],[ExternalVersionIdentifier],[MetadataJson], [RowValidFromUtc], [RowValidToUtc])\r\nSELECT @Cpr, @PersonId, @PersonStatusId, GETDATE(), GETDATE(), NEWID(), '{\"version\":0}', GETDATE(), '9999-12-31 23:59:59.997'";
            command.Parameters.AddWithValue("Cpr", testPerson.CivilRegistrationIdentifier);
            command.Parameters.AddWithValue("PersonId", personId);
            command.Parameters.AddWithValue("PersonStatusId", _personStatusId);

            await using var reader = await command.ExecuteReaderAsync();
            reader.Read();
        }
    }

    private record UnemploymentFundMembership(string Code, DateTime StartDate, DateTime? EndDate);

    private record ExternalOperatorRun(string JobCenterCode, DateTime StartDate, DateTime EndDate, string Cvr);
}