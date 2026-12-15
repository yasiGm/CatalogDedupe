using System.Data;
using CatalogDedupe.Core.Models;
using Microsoft.Data.SqlClient;

namespace CatalogDedupe.Core.Persistence;

/// <summary>
/// Thin ADO.NET persistence layer for SQL Server. Uses parameterised commands
/// throughout — no string-concatenated SQL. Optional: the pipeline runs fully
/// without a database connection; these methods are only used when a
/// connection string is provided (see the README).
/// </summary>
public sealed class CatalogRepository
{
    private readonly string _connectionString;

    public CatalogRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task SaveMatchAsync(MatchCandidate match, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.MatchResult (LeftVendor, LeftRowId, RightVendor, RightRowId, Score, Decision, CreatedAtUtc)
            VALUES (@LeftVendor, @LeftRowId, @RightVendor, @RightRowId, @Score, @Decision, SYSUTCDATETIME());
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@LeftVendor", match.Left.SourceVendor);
        command.Parameters.AddWithValue("@LeftRowId", match.Left.SourceRowId);
        command.Parameters.AddWithValue("@RightVendor", match.Right.SourceVendor);
        command.Parameters.AddWithValue("@RightRowId", match.Right.SourceRowId);
        command.Parameters.AddWithValue("@Score", match.Score);
        command.Parameters.AddWithValue("@Decision", match.Decision.ToString());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Calls the SQL Server-side blocking procedure (sql/GetCandidatePairs.sql) that
    /// pre-filters candidate pairs by normalized brand + category before they're
    /// scored — the path used for large batches where in-memory blocking in
    /// <see cref="Matching.MatchEngine"/> would be too slow.
    /// </summary>
    public async Task<int> GetCandidatePairCountAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.GetCandidatePairs", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var count = 0;
        while (await reader.ReadAsync(cancellationToken)) count++;
        return count;
    }
}
