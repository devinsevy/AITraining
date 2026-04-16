using Dapper;
using Microsoft.Data.Sqlite;
using Pickleball.Shared.Models;

namespace Pickleball.Shared.Data;

public sealed class DapperPaddleCatalog : IDapperPaddleCatalog
{
    public async Task<IReadOnlyList<Paddle>> GetPaddlesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = new SqliteConnection(AppDatabase.GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        var paddles = await connection.QueryAsync<Paddle>(
            new CommandDefinition(
                """
                SELECT Id, Title, Description, ImageUrl
                FROM Paddles
                ORDER BY Title;
                """,
                cancellationToken: cancellationToken));

        return paddles.AsList();
    }

    public async Task<PaddleDetail?> GetPaddleDetailAsync(int paddleId, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqliteConnection(AppDatabase.GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        var paddle = await connection.QuerySingleOrDefaultAsync<Paddle>(
            new CommandDefinition(
                """
                SELECT Id, Title, Description, ImageUrl
                FROM Paddles
                WHERE Id = @PaddleId;
                """,
                new { PaddleId = paddleId },
                cancellationToken: cancellationToken));

        if (paddle is null)
        {
            return null;
        }

        var reviews = await connection.QueryAsync<PaddleReview>(
            new CommandDefinition(
                """
                SELECT Id, PaddleId, ReviewerName, Rating, Comment
                FROM Reviews
                WHERE PaddleId = @PaddleId
                ORDER BY Rating DESC, ReviewerName;
                """,
                new { PaddleId = paddleId },
                cancellationToken: cancellationToken));

        return new PaddleDetail
        {
            Paddle = paddle,
            Reviews = reviews.AsList()
        };
    }
}
