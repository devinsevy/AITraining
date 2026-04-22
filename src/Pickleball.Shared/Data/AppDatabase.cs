using Microsoft.Data.Sqlite;

namespace Pickleball.Shared.Data;

public static class AppDatabase
{
    private static readonly PaddleSeed[] Paddles =
    [
        new(1, "Control Pro 16", "A balanced paddle built for resets, patient dinks, and dependable all-court control.", "https://picsum.photos/seed/paddle-control-pro/900/600"),
        new(2, "Velocity Carbon X", "A thermoformed carbon paddle with a bigger sweet spot and a crisp pop for aggressive drives.", "https://picsum.photos/seed/paddle-velocity-carbon/900/600"),
        new(3, "Soft Touch Elite", "A soft-feeling face that rewards placement and finesse when the kitchen gets crowded.", "https://picsum.photos/seed/paddle-soft-touch/900/600"),
        new(4, "Spin Forge Max", "Textured surface and a slightly elongated shape for players who love heavy topspin and reach.", "https://picsum.photos/seed/paddle-spin-forge/900/600"),
        new(5, "Power Rally S", "A lively paddle made for quick hands, punch volleys, and pace off the serve return.", "https://picsum.photos/seed/paddle-power-rally/900/600"),
        new(6, "Court Craft Air", "A lightweight option that stays fast at the net without giving up too much stability.", "https://picsum.photos/seed/paddle-court-craft/900/600")
    ];

    private static readonly ReviewSeed[] Reviews =
    [
        new(1, 1, "Morgan", 5, "Super easy to control on drops and thirds. It feels steady even when I am stretched out wide."),
        new(2, 1, "Casey", 4, "Really forgiving paddle with plenty of touch. I wish it had just a little more put-away power."),
        new(3, 1, "Jordan", 5, "The control is excellent and the face still gives me enough pop for counters."),
        new(4, 2, "Taylor", 5, "Fast through the zone and very lively off the face. Drives and speed-ups feel effortless."),
        new(5, 2, "Alex", 4, "Great sweet spot and nice spin. It took me a couple games to adjust to the firmer response."),
        new(6, 2, "Riley", 5, "If you like attacking, this paddle is a blast without feeling wild."),
        new(7, 3, "Jamie", 4, "Perfect for soft game players. Resets come off mellow and predictable."),
        new(8, 3, "Parker", 5, "Feels plush in hand and made my kitchen game noticeably more consistent."),
        new(9, 3, "Dakota", 4, "Less power than some thermoformed paddles, but the touch is fantastic."),
        new(10, 4, "Avery", 5, "The texture grabs the ball really well. My topspin roll volleys have more action now."),
        new(11, 4, "Quinn", 4, "Nice reach and plenty of spin. The elongated shape took a day to get used to."),
        new(12, 4, "Skyler", 5, "One of the better spin paddles I have used lately and it still feels stable."),
        new(13, 5, "Reese", 4, "Quick at the net and very punchy. Fun paddle if you like countering hard."),
        new(14, 5, "Cameron", 5, "This one makes hands battles easy. It is fast and has enough weight behind the ball."),
        new(15, 5, "Harper", 4, "Solid power paddle that still feels manageable on blocks."),
        new(16, 6, "Logan", 5, "Very maneuverable. It is my favorite option for quick exchanges and resets."),
        new(17, 6, "Emerson", 4, "Lightweight and comfortable. I added a little edge tape and it felt perfect."),
        new(18, 6, "Finley", 5, "Great blend of speed and feel. It never feels sluggish in transition.")
    ];

    public static string GetConnectionString()
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = GetDatabasePath(),
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        };

        return builder.ToString();
    }

    public static string GetDatabasePath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var slnxPath = Path.Combine(directory.FullName, "PickleballApps.slnx");
            if (File.Exists(slnxPath))
            {
                return Path.Combine(directory.FullName, "data", "pickleball.db");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "data", "pickleball.db");
    }

    public static async Task EnsureCreatedAndSeededAsync(CancellationToken cancellationToken = default)
    {
        var databasePath = GetDatabasePath();
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

        await using var connection = new SqliteConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        await using var pragmaCommand = connection.CreateCommand();
        pragmaCommand.CommandText = "PRAGMA foreign_keys = ON;";
        await pragmaCommand.ExecuteNonQueryAsync(cancellationToken);

        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);

        await ExecuteAsync(connection, transaction,
            """
            CREATE TABLE IF NOT EXISTS Paddles (
                Id INTEGER PRIMARY KEY,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                ImageUrl TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Reviews (
                Id INTEGER PRIMARY KEY,
                PaddleId INTEGER NOT NULL,
                ReviewerName TEXT NOT NULL,
                Rating INTEGER NOT NULL,
                Comment TEXT NOT NULL,
                FOREIGN KEY (PaddleId) REFERENCES Paddles (Id) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS IX_Reviews_PaddleId ON Reviews (PaddleId);
            """,
            cancellationToken);

        foreach (var paddle in Paddles)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                INSERT OR IGNORE INTO Paddles (Id, Title, Description, ImageUrl)
                VALUES ($id, $title, $description, $imageUrl);
                """;
            command.Parameters.AddWithValue("$id", paddle.Id);
            command.Parameters.AddWithValue("$title", paddle.Title);
            command.Parameters.AddWithValue("$description", paddle.Description);
            command.Parameters.AddWithValue("$imageUrl", paddle.ImageUrl);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var review in Reviews)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                INSERT OR IGNORE INTO Reviews (Id, PaddleId, ReviewerName, Rating, Comment)
                VALUES ($id, $paddleId, $reviewerName, $rating, $comment);
                """;
            command.Parameters.AddWithValue("$id", review.Id);
            command.Parameters.AddWithValue("$paddleId", review.PaddleId);
            command.Parameters.AddWithValue("$reviewerName", review.ReviewerName);
            command.Parameters.AddWithValue("$rating", review.Rating);
            command.Parameters.AddWithValue("$comment", review.Comment);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        // Idempotent migration: add IsFavorited column if it doesn't exist yet.
        await using var columnCheckCommand = connection.CreateCommand();
        columnCheckCommand.CommandText = "PRAGMA table_info(Reviews);";
        var columnExists = false;
        await using (var reader = await columnCheckCommand.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                if (string.Equals(reader.GetString(1), "IsFavorited", StringComparison.OrdinalIgnoreCase))
                {
                    columnExists = true;
                    break;
                }
            }
        }

        if (!columnExists)
        {
            await using var alterCommand = connection.CreateCommand();
            alterCommand.CommandText = "ALTER TABLE Reviews ADD COLUMN IsFavorited INTEGER NOT NULL DEFAULT 0;";
            await alterCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task ExecuteAsync(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private sealed record PaddleSeed(int Id, string Title, string Description, string ImageUrl);

    private sealed record ReviewSeed(int Id, int PaddleId, string ReviewerName, int Rating, string Comment);
}
