using Domain.Infrastructure.Migrations;

namespace Domain.Sms.Infrastracture.Migrations;

/// <summary>
/// Creates the SMS table with a customer reference and a snapshot of the recipient phone number.
/// </summary>
internal sealed class CreateSmsMigration : IDatabaseMigration
{
    /// <inheritdoc />
    public long Version => 3;

    /// <inheritdoc />
    public string Sql => """
        CREATE TABLE sms (
            id TEXT NOT NULL PRIMARY KEY,
            status INTEGER NOT NULL,
            status_changed_date_utc TEXT NOT NULL,
            customer_id TEXT REFERENCES customers (id) ON DELETE SET NULL,
            phone TEXT NOT NULL,
            template_id TEXT NOT NULL,
            text TEXT NOT NULL,
            provider_data_json TEXT,
            provider_name TEXT,
            provider_sms_id TEXT,
            provider_error_code TEXT,
            provider_error_message TEXT
        );

        CREATE INDEX ix_sms_customer_id ON sms (customer_id);
        """;
}
