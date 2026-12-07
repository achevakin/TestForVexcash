using Domain.Sms.Domain.SmsSending.ValueObjects;

namespace Domain.DynamicSettings.Domain.Models;

/// <summary>
/// Configures authentication, the default originator and retry behavior for MessageBird.
/// </summary>
public sealed record MessageBirdSettings
{
    /// <summary>
    /// The access key used to authenticate MessageBird requests.
    /// </summary>
    public string AccessKey { get; init; } = string.Empty;

    /// <summary>
    /// The sender name or number used when the SMS request has no originator.
    /// </summary>
    public MessageBirdOriginator Originator { get; init; } = new(string.Empty);

    /// <summary>
    /// The maximum number of explicit recipients in one SMS request.
    /// </summary>
    public int MaxRecipientCount { get; init; } = 50;

    /// <summary>
    /// Whether to retry HTTP 429 responses.
    /// </summary>
    public bool RetryOnTooManyRequests { get; init; } = true;

    /// <summary>
    /// The maximum number of retries after the initial request.
    /// </summary>
    public int MaxRetryCount { get; init; } = 3;

    /// <summary>
    /// The backoff for the first retry, before jitter, in milliseconds.
    /// </summary>
    public int InitialRetryDelayMilliseconds { get; init; } = 250;

    /// <summary>
    /// The factor by which the backoff increases with each retry.
    /// </summary>
    public double RetryBackoffMultiplier { get; init; } = 2;

    /// <summary>
    /// The inclusive upper bound of the random delay added to each retry, in milliseconds.
    /// </summary>
    public int MaxRetryJitterMilliseconds { get; init; } = 100;

    /// <inheritdoc />
    public override string ToString() => nameof(MessageBirdSettings);
}
