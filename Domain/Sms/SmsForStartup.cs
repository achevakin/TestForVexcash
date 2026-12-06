using Domain.Sms.Domain.SmsSending.Rules;
using Domain.Sms.Domain.SmsSending.Rules.Interfaces;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain.Sms;

/// <summary>
/// Dependency injection extensions for the SMS bounded context.
/// </summary>
internal static class SmsForStartup
{
    private const int MessageBirdPooledConnectionLifetimeMinutes = 5;

    /// <summary>
    /// Registers the SMS domain services, the MessageBird integration, and its named HTTP client.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDomainSmsServices(this IServiceCollection services)
    {
        services.TryAddScoped<ISmsRules, SmsRules>();

        // infra
        services
            .AddHttpClient(MessageBirdIntegrationService.HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(MessageBirdPooledConnectionLifetimeMinutes),
            })
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

        services.TryAddScoped<IMessageBirdIntegrationService, MessageBirdIntegrationService>();
        services.TryAddScoped<ISmsSender, MessageBirdSmsSender>();

        return services;
    }
}
