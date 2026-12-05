using Domain.Sms;
using Microsoft.Extensions.DependencyInjection;

namespace Domain;

/// <summary>
/// Extensions for Domain layer for DI
/// </summary>
public static class DomainForStartup
{
    /// <summary>
    /// Add services of Domain layer for DI
    /// </summary>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddDomainSmsServices();

        return services;
    }
}
