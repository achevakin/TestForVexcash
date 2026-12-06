using Domain.Infrastructure.Migrations;

namespace Domain.Customer.Infrastructure.Migrations;

/// <summary>
/// Creates the customer table and enforces uniqueness of credit numbers.
/// </summary>
internal sealed class CreateCustomersMigration : IDatabaseMigration
{
    /// <inheritdoc />
    public long Version => 1;

    /// <inheritdoc />
    public string Sql => """
        CREATE TABLE customers (
            id TEXT NOT NULL PRIMARY KEY,
            name TEXT NOT NULL,
            phone TEXT NOT NULL,
            credit_number TEXT NOT NULL UNIQUE,
            amount TEXT NOT NULL,
            due_date TEXT NOT NULL
        );
        """;
}
