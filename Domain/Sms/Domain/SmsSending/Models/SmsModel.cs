using Domain.Sms.Domain.SmsSending.Enums;
using System.Text.Json.Nodes;

namespace Domain.Sms.Domain.SmsSending.Models;

internal record class SmsModel
{
    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required SmsStatus Status { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required DateTime StatusChangedDateUtc { get; init; }

    /// <summary>
    /// Data from SMS provider
    /// </summary>
    public required JsonObject? ProviderDataJson { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderName { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderId { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderErrorCode { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderErrorMessage { get; init; }
}
