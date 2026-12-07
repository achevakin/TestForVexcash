using System.Text.Json;
using Dapper;
using Domain.DynamicSettings.Domain.Repositories;
using Domain.DynamicSettings.Infrastructure.Serialization;
using Domain.Infrastructure.Database;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Infrastructure.Repositories;

/// <inheritdoc cref="IDynamicSettingsRepository"/>
internal sealed class DynamicSettingsRepository : IDynamicSettingsRepository
{
    private readonly IDbConnectionManager _connectionManager;

    /// <summary>
    /// Initializes the repository with the scoped connection manager.
    /// </summary>
    /// <param name="connectionManager">Provides the SQLite connection.</param>
    public DynamicSettingsRepository(IDbConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    /// <inheritdoc />
    public async Task<DynamicSettingsModel?> GetOrDefaultAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT settings_json
            FROM dynamic_settings
            WHERE is_active = 1;
            """;

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var json = await connection.QuerySingleOrDefaultAsync<string>(command);
        return json is null
            ? null
            : JsonSerializer.Deserialize(json, DynamicSettingsJsonContext.Snapshot.DynamicSettings)
                ?? throw new JsonException("The active dynamic settings must be a JSON object.");
    }

    /// <inheritdoc />
    public async Task SaveAsync(DynamicSettingsModel settings, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dynamic_settings SET is_active = 0 WHERE is_active = 1;

            INSERT INTO dynamic_settings (settings_json, is_active)
            VALUES (@SettingsJson, 1);
            """;

        var json = JsonSerializer.Serialize(settings, DynamicSettingsJsonContext.Snapshot.DynamicSettings);
        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        using var transaction = connection.BeginTransaction();

        cancellationToken.ThrowIfCancellationRequested();
        await connection.ExecuteAsync(sql, new { SettingsJson = json }, transaction: transaction);
        cancellationToken.ThrowIfCancellationRequested();
        transaction.Commit();
    }
}
