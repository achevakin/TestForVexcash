using Domain.Infrastructure.Migrations;

namespace Domain.DynamicSettings.Infrastructure.Migrations;

/// <summary>
/// Creates the settings history table and enforces a single active version.
/// </summary>
internal sealed class CreateDynamicSettingsMigration : IDatabaseMigration
{
    /// <inheritdoc />
    public long Version => 4;

    /// <inheritdoc />
    public string Sql => """
        CREATE TABLE dynamic_settings (
            id INTEGER PRIMARY KEY,
            settings_json TEXT NOT NULL,
            is_active INTEGER NOT NULL CHECK (is_active IN (0, 1)),
            created_at_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE UNIQUE INDEX ux_dynamic_settings_active
            ON dynamic_settings (is_active)
            WHERE is_active = 1;
        """;
}
