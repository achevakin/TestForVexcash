using Domain;
using Microsoft.Extensions.DependencyInjection;
using TestSupport;

namespace Domain.Tests.Infrastructure;

internal sealed class DomainTestHost : IAsyncDisposable
{
    private readonly TemporaryDatabase _database = new();

    public async Task<ServiceProvider> CreateServicesAsync(Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection().AddDomainServices();
        _database.Register(services);
        configure?.Invoke(services);

        var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true,
        });

        try
        {
            await provider.MigrateDatabaseAsync(CancellationToken.None);
            return provider;
        }
        catch
        {
            await provider.DisposeAsync();
            throw;
        }
    }

    public ValueTask DisposeAsync()
    {
        _database.Dispose();
        return ValueTask.CompletedTask;
    }
}
