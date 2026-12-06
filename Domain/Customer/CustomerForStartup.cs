using Domain.Customer.Application.UseCases.Interfaces;
using Domain.Customer.Application.UseCases.Realizations;
using Domain.Customer.Domain.Repositories;
using Domain.Customer.Infrastructure.Migrations;
using Domain.Customer.Infrastructure.Repositories;
using Domain.Infrastructure.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain.Customer;

/// <summary>
/// Dependency injection extensions for the Customer bounded context.
/// </summary>
internal static class CustomerForStartup
{
    /// <summary>
    /// Registers customer use cases, storage and migrations.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDomainCustomerServices(this IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDatabaseMigration, CreateCustomersMigration>());
        services.TryAddScoped<ICustomerRepository, CustomerRepository>();
        services.TryAddScoped<CustomerUseCaseManager>();
        services.TryAddScoped<ICustomerUseCaseManager>(
            provider => provider.GetRequiredService<CustomerUseCaseManager>());
        services.TryAddScoped<ICustomerGettingUseCaseManager>(
            provider => provider.GetRequiredService<CustomerUseCaseManager>());

        return services;
    }
}
