using System.Data;
using Domain.Infrastructure.Database;
using Microsoft.Data.Sqlite;

namespace Domain.Infrastructure.Dapper;

/// <summary>
/// Owns and opens one connection per dependency injection scope.
/// </summary>
internal sealed class SqliteConnectionManager : IDbConnectionManager, IDisposable
{
    private const string ConnectionString = "Data Source=testforvexcash.db;Foreign Keys=True";

    private readonly SqliteConnection _connection;
    private readonly SemaphoreSlim _openLock = new(1, 1);

    public SqliteConnectionManager() : this(ConnectionString)
    {
    }

    internal SqliteConnectionManager(string connectionString)
    {
        _connection = new SqliteConnection(connectionString);
    }

    /// <inheritdoc />
    public async Task<IDbConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        await _openLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync(cancellationToken);
            }

            return _connection;
        }
        finally
        {
            _openLock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _connection.Dispose();
        _openLock.Dispose();
    }
}
