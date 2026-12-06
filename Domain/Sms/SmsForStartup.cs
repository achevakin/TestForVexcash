using Domain.Infrastructure.Migrations;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Application.UseCases.Realizations;
using Domain.Sms.Domain.SmsSending.Managers;
using Domain.Sms.Domain.SmsSending.Managers.Interfaces;
using Domain.Sms.Domain.SmsSending.Repositories;
using Domain.Sms.Domain.SmsSending.Rules;
using Domain.Sms.Domain.SmsSending.Rules.Interfaces;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Domain.Templates.Managers;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Infrastracture.Migrations;
using Domain.Sms.Infrastracture.Repositories;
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
    /// Registers SMS template management, domain services and the MessageBird integration.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDomainSmsServices(this IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDatabaseMigration, CreateSmsTemplatesMigration>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDatabaseMigration, CreateSmsMigration>());
        services.TryAddScoped<ISmsTemplateRepository, SmsTemplateRepository>();
        services.TryAddScoped<ISmsRepository, SmsRepository>();
        services.TryAddScoped<ISmsTemplateUseCaseManager, SmsTemplateUseCaseManager>();
        services.TryAddScoped<ISmsSendingUseCaseManager, SmsSendingUseCaseManager>();
        services.TryAddScoped<ISmsHistoryUseCaseManager, SmsHistoryUseCaseManager>();
        services.TryAddScoped<ISmsSendingManager, SmsSendingManager>();
        services.TryAddScoped<ISmsTemplateManager, SmsTemplateManager>();
        services.TryAddScoped<ISmsTemplateRanderingManager, SmsTemplateRenderingManager>();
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
