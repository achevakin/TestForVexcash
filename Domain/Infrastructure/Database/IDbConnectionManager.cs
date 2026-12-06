using System.Data;

namespace Domain.Infrastructure.Database;

/// <summary>
/// Provides the database connection owned by the current scope.
/// </summary>
internal interface IDbConnectionManager
{
    /// <summary>
    /// Returns the scope's open connection. The manager owns and disposes it.
    /// </summary>
    /// <param name="cancellationToken">Cancels waiting for the connection to open.</param>
    /// <returns>The open database connection.</returns>
    Task<IDbConnection> GetConnectionAsync(CancellationToken cancellationToken);
}
