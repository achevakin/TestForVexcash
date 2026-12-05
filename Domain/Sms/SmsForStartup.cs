using Domain.Sms.Domain.SmsSending.Rules;
using Domain.Sms.Domain.SmsSending.Rules.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain.Sms;

/// <summary>
/// Extensions forSMS bounded context for DI
/// </summary>
internal static class SmsForStartup
{
    /// <summary>
    /// Add services for SMS bounded context for DI
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddDomainSmsServices(this IServiceCollection services)
    {
        services.TryAddScoped<ISmsRules, SmsRules>();

        return services;
    }
}
