using Domain.DynamicSettings.Domain.Models;
using Domain.Sms.Domain.SmsSending.ValueObjects;

namespace Api.DynamicSettings.Models;

/// <summary>
/// Describes MessageBird sending behavior exposed by the settings endpoint.
/// </summary>
/// <param name="Originator">The default sender name or number.</param>
/// <param name="MaxRecipientCount">The limit on explicit recipients per request.</param>
/// <param name="RetryOnTooManyRequests">Whether HTTP 429 responses are retried.</param>
/// <param name="MaxRetryCount">The maximum number of retries after the initial request.</param>
/// <param name="InitialRetryDelayMilliseconds">The initial retry delay before jitter.</param>
/// <param name="RetryBackoffMultiplier">The factor that increases the delay for each retry.</param>
/// <param name="MaxRetryJitterMilliseconds">The maximum random delay added to each retry.</param>
public sealed record MessageBirdSettingsResponse(
    MessageBirdOriginator Originator,
    int MaxRecipientCount,
    bool RetryOnTooManyRequests,
    int MaxRetryCount,
    int InitialRetryDelayMilliseconds,
    double RetryBackoffMultiplier,
    int MaxRetryJitterMilliseconds)
{
    internal static MessageBirdSettingsResponse FromSettings(MessageBirdSettings settings) => new(
        settings.Originator,
        settings.MaxRecipientCount,
        settings.RetryOnTooManyRequests,
        settings.MaxRetryCount,
        settings.InitialRetryDelayMilliseconds,
        settings.RetryBackoffMultiplier,
        settings.MaxRetryJitterMilliseconds);
}
