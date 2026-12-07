using System.ComponentModel.DataAnnotations;
using Domain.DynamicSettings.Domain.Models;
using Domain.Sms.Domain.SmsSending.ValueObjects;

namespace Domain.DynamicSettings.Application.Models.Input;

/// <summary>
/// Applies partial changes to the MessageBird settings.
/// </summary>
/// <remarks>Omitted members, explicit null and blank strings preserve the current values.</remarks>
public sealed class MessageBirdSettingsPatchRequest
{
    /// <summary>
    /// The new access key.
    /// </summary>
    [RegularExpression(@"\A(?:\s*|[^\s\p{Cc}]+)\z")]
    public string? AccessKey { get; init; }

    /// <summary>
    /// The new default originator.
    /// </summary>
    public MessageBirdOriginator? Originator { get; init; }

    /// <summary>
    /// The maximum number of explicit recipients in one SMS request.
    /// </summary>
    [Range(1, 1_000)]
    public int? MaxRecipientCount { get; init; }

    /// <summary>
    /// Whether to retry HTTP 429 responses.
    /// </summary>
    public bool? RetryOnTooManyRequests { get; init; }

    /// <summary>
    /// The maximum number of retries after the initial request.
    /// </summary>
    [Range(0, 10)]
    public int? MaxRetryCount { get; init; }

    /// <summary>
    /// The backoff for the first retry, before jitter, in milliseconds.
    /// </summary>
    [Range(0, 60_000)]
    public int? InitialRetryDelayMilliseconds { get; init; }

    /// <summary>
    /// The factor by which the backoff increases with each retry.
    /// </summary>
    [Range(1.0, 3.0)]
    public double? RetryBackoffMultiplier { get; init; }

    /// <summary>
    /// The inclusive upper bound of the random delay added to each retry, in milliseconds.
    /// </summary>
    [Range(0, 60_000)]
    public int? MaxRetryJitterMilliseconds { get; init; }

    /// <summary>
    /// Applies the supplied values to the current MessageBird settings.
    /// </summary>
    internal MessageBirdSettings ApplyTo(MessageBirdSettings settings)
    {
        return settings with
        {
            AccessKey = string.IsNullOrWhiteSpace(AccessKey) ? settings.AccessKey : AccessKey,
            Originator = Originator is { IsEmpty: false } ? Originator : settings.Originator,
            MaxRecipientCount = MaxRecipientCount ?? settings.MaxRecipientCount,
            RetryOnTooManyRequests = RetryOnTooManyRequests ?? settings.RetryOnTooManyRequests,
            MaxRetryCount = MaxRetryCount ?? settings.MaxRetryCount,
            InitialRetryDelayMilliseconds = InitialRetryDelayMilliseconds ?? settings.InitialRetryDelayMilliseconds,
            RetryBackoffMultiplier = RetryBackoffMultiplier ?? settings.RetryBackoffMultiplier,
            MaxRetryJitterMilliseconds = MaxRetryJitterMilliseconds ?? settings.MaxRetryJitterMilliseconds,
        };
    }
}
