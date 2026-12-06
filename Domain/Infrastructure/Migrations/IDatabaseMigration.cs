namespace Domain.Infrastructure.Migrations;

/// <summary>
/// Defines a versioned change to the database schema.
/// </summary>
internal interface IDatabaseMigration
{
    /// <summary>
    /// A globally unique version used to order migrations from all bounded contexts.
    /// </summary>
    long Version { get; }

    /// <summary>
    /// The SQL statements to execute for this version.
    /// </summary>
    string Sql { get; }
}
