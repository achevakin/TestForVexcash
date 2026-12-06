using Dapper;
using Domain.Infrastructure.Database;

namespace Domain.Infrastructure.Migrations;

/// <summary>
/// Applies database migrations and records their versions.
/// </summary>
internal sealed class DatabaseMigrator
{
    private readonly IDbConnectionManager _connectionManager;
    private readonly IEnumerable<IDatabaseMigration> _registeredMigrationList;

    /// <summary>
    /// Initializes the migrator with database access and the registered migration list.
    /// </summary>
    /// <param name="connectionManager">Provides the database connection.</param>
    /// <param name="registeredMigrationList">The migrations registered by the bounded contexts.</param>
    public DatabaseMigrator(IDbConnectionManager connectionManager, IEnumerable<IDatabaseMigration> registeredMigrationList)
    {
        _connectionManager = connectionManager;
        _registeredMigrationList = registeredMigrationList;
    }

    /// <summary>
    /// Applies pending migrations in version order within a single transaction.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of migrations applied.</returns>
    public async Task<int> MigrateAsync(CancellationToken cancellationToken)
    {
        var migrationList = _registeredMigrationList.OrderBy(migration => migration.Version).ToList();
        if (migrationList.Select(migration => migration.Version).Distinct().Count() != migrationList.Count)
        {
            throw new InvalidOperationException("Database migration versions must be unique.");
        }

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        const string createHistorySql = """
            CREATE TABLE IF NOT EXISTS schema_migrations (
                version INTEGER NOT NULL PRIMARY KEY,
                applied_at_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;
        await connection.ExecuteAsync(new CommandDefinition(
            createHistorySql, transaction: transaction, cancellationToken: cancellationToken));

        const string readHistorySql = "SELECT version FROM schema_migrations;";
        var appliedVersionSet = (await connection.QueryAsync<long>(new CommandDefinition(
            readHistorySql, transaction: transaction, cancellationToken: cancellationToken))).ToHashSet();

        const string recordVersionSql = "INSERT INTO schema_migrations (version) VALUES (@Version);";
        var appliedCount = 0;
        foreach (var migration in migrationList)
        {
            if (appliedVersionSet.Contains(migration.Version))
            {
                continue;
            }

            await connection.ExecuteAsync(new CommandDefinition(
                migration.Sql, transaction: transaction, cancellationToken: cancellationToken));
            await connection.ExecuteAsync(new CommandDefinition(
                recordVersionSql, new { migration.Version }, transaction, cancellationToken: cancellationToken));

            appliedCount++;
        }

        cancellationToken.ThrowIfCancellationRequested();
        transaction.Commit();
        return appliedCount;
    }
}
