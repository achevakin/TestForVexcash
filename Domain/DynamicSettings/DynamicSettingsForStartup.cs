using Domain.DynamicSettings.Application.Caching;
using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Domain.DynamicSettings.Application.UseCases.Realizations;
using Domain.DynamicSettings.Domain.Repositories;
using Domain.DynamicSettings.Infrastructure.Migrations;
using Domain.DynamicSettings.Infrastructure.Repositories;
using Domain.Infrastructure.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain.DynamicSettings;

/// <summary>
/// Dependency injection extensions for the dynamic settings bounded context.
/// </summary>
internal static class DynamicSettingsForStartup
{
    /// <summary>
    /// Registers the settings cache, manager, repository and migration.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDomainDynamicSettingsServices(this IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDatabaseMigration, CreateDynamicSettingsMigration>());
        services.TryAddScoped<IDynamicSettingsRepository, DynamicSettingsRepository>();
        services.TryAddSingleton<DynamicSettingsCache>();
        services.TryAddScoped<DynamicSettingsManager>();
        services.TryAddScoped<IDynamicSettingsReader>(
            provider => provider.GetRequiredService<DynamicSettingsManager>());
        services.TryAddScoped<IDynamicSettingsWriter>(
            provider => provider.GetRequiredService<DynamicSettingsManager>());

        return services;
    }
}
