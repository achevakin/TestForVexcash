using Domain.Sms.Domain.SmsSending.Enums;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using System.Text.Json.Nodes;

namespace Domain.Sms.Domain.SmsSending.Models;

/// <summary>
/// An SMS message with its recipient, sending status, and provider result.
/// </summary>
public record class SmsModel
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
    /// Recipient info
    /// </summary>
    public required SmsRecipient Recipient { get; init; }

    /// <summary>
    /// ID of template
    /// </summary>
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// Text of SMS message
    /// </summary>
    public required string Text { get; init; }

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
    public required string? ProviderSmsId { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderErrorCode { get; init; }

    /// <summary>
    /// Our surrgate ID
    /// </summary>
    public required string? ProviderErrorMessage { get; init; }
}
