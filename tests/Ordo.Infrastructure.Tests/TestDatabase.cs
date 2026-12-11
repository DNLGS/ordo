using Microsoft.EntityFrameworkCore;
using Npgsql;
using Ordo.Infrastructure.Persistence;

namespace Ordo.Infrastructure.Tests;

/// <summary>A throwaway database on the Docker Compose PostgreSQL (D-033).</summary>
public sealed class TestDatabase : IAsyncLifetime, IDbContextFactory<OrdoDbContext>
{
    public string ConnectionString { get; } = BuildConnectionString();

    public OrdoDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<OrdoDbContext>().UseNpgsql(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        NpgsqlConnection.ClearAllPools();
    }

    private static string BuildConnectionString()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, ".env")))
            directory = directory.Parent;
        var env = directory ?? throw new InvalidOperationException("Create the .env file with ORDO_DB_PASSWORD and run 'docker compose up -d'.");
        var password = File.ReadLines(Path.Combine(env.FullName, ".env"))
            .First(line => line.StartsWith("ORDO_DB_PASSWORD="))["ORDO_DB_PASSWORD=".Length..];

        return new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1", Port = 5433, Username = "ordo", Password = password,
            Database = $"ordo_test_{Guid.NewGuid():N}",
        }.ConnectionString;
    }
}
