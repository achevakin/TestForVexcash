using Domain.Infrastructure.Dapper;
using Domain.Infrastructure.Database;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace TestSupport;

internal sealed class TemporaryDatabase : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("TestForVexcash-");

    public void Register(IServiceCollection services)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(_directory.FullName, "tests.db"),
            ForeignKeys = true,
            Pooling = false,
        }.ToString();

        services.RemoveAll<IDbConnectionManager>();
        services.AddScoped<IDbConnectionManager>(_ => new SqliteConnectionManager(connectionString));
    }

    public void Dispose() => _directory.Delete(recursive: true);
}
