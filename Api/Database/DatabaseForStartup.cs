using Domain;

namespace Api.Database;

/// <summary>
/// Runs database startup tasks for the HTTP host.
/// </summary>
internal static class DatabaseForStartup
{
    /// <summary>
    /// Applies pending migrations before the API starts accepting requests.
    /// </summary>
    /// <param name="app">The API host.</param>
    public static async Task ApplyDatabaseMigrationsAsync(this WebApplication app)
    {
        var appliedMigrationCount = await app.Services.MigrateDatabaseAsync(app.Lifetime.ApplicationStopping);
        if (appliedMigrationCount > 0)
        {
            app.Logger.LogInformation("Applied {MigrationCount} database migration(s).", appliedMigrationCount);
        }
    }
}
