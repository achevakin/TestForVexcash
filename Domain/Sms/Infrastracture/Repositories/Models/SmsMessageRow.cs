using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.Enums;

namespace Domain.Sms.Infrastracture.Repositories.Models;

/// <summary>
/// Represents a row read from the SMS table.
/// </summary>
internal sealed class SmsMessageRow
{
    /// <summary>
    /// The identifier of the SMS in this system.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The identifier of the template used to render the message.
    /// </summary>
    public required Guid TemplateId { get; init; }

    /// <summary>
    /// The recipient phone number recorded for the sending attempt.
    /// </summary>
    public required PhoneNumber Phone { get; init; }

    /// <summary>
    /// The rendered SMS text.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// The current sending status of the SMS.
    /// </summary>
    public required SmsStatus Status { get; init; }

    /// <summary>
    /// The time of the last status change, stored as a round-trip UTC timestamp.
    /// </summary>
    public required string StatusChangedDateUtc { get; init; }

    /// <summary>
    /// The response data returned by the SMS provider, stored as JSON when available.
    /// </summary>
    public string? ProviderDataJson { get; init; }

    /// <summary>
    /// The name of the SMS provider selected for the sending attempt.
    /// </summary>
    public string? ProviderName { get; init; }

    /// <summary>
    /// The message identifier assigned by the SMS provider, when available.
    /// </summary>
    public string? ProviderSmsId { get; init; }

    /// <summary>
    /// The sending error code, when available.
    /// </summary>
    public string? ProviderErrorCode { get; init; }

    /// <summary>
    /// The sending error description, when available.
    /// </summary>
    public string? ProviderErrorMessage { get; init; }
}
