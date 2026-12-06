using Api.Customer.UseCases;
using Api.OpenApi;
using Api.Serialization;

namespace Api;

/// <summary>
/// Dependency injection extensions for the HTTP API.
/// </summary>
internal static class ApiForStartup
{
    /// <summary>
    /// Registers controllers, API use cases, JSON serialization and OpenAPI.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddControllers().AddApiSerialization();
        services.AddApiOpenApi();
        services.AddScoped<CustomerApiUseCaseManager>();
        return services;
    }
}
