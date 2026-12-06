using Domain.Customer;
using Domain.DynamicSettings;
using Domain.Infrastructure.Dapper;
using Domain.Infrastructure.Migrations;
using Domain.Sms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain;

/// <summary>
/// Extensions for Domain layer for DI
/// </summary>
public static class DomainForStartup
{
    /// <summary>
    /// Add services of Domain layer for DI
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddDapperServices();
        services.TryAddScoped<DatabaseMigrator>();
        services.AddDomainCustomerServices();
        services.AddDomainDynamicSettingsServices();
        services.AddDomainSmsServices();

        return services;
    }

    /// <summary>
    /// Applies pending database migrations registered by the domain contexts.
    /// </summary>
    /// <param name="services">The service provider used to create the migration scope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of migrations applied.</returns>
    public static async Task<int> MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        var migrator = scope.ServiceProvider.GetRequiredService<DatabaseMigrator>();
        return await migrator.MigrateAsync(cancellationToken);
    }
}
