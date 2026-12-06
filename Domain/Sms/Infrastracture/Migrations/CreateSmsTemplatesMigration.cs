using Domain.Infrastructure.Migrations;

namespace Domain.Sms.Infrastracture.Migrations;

/// <summary>
/// Creates the SMS template table and enforces uniqueness of aliases.
/// </summary>
internal sealed class CreateSmsTemplatesMigration : IDatabaseMigration
{
    /// <inheritdoc />
    public long Version => 2;

    /// <inheritdoc />
    public string Sql => """
        CREATE TABLE sms_templates (
            id TEXT NOT NULL PRIMARY KEY,
            alias TEXT NOT NULL UNIQUE,
            text TEXT NOT NULL
        );
        """;
}
