using System.Text.Json.Nodes;
using Domain.Sms.Domain.SmsSending.Enums;
using Domain.Sms.Domain.SmsSending.Exceptions;
using Domain.Sms.Domain.SmsSending.ValueObjects;

namespace Domain.Sms.Domain.SmsSending.Models;

/// <summary>
/// An SMS message with its recipient, sending status, and provider result.
/// </summary>
public record class SmsModel
{
    /// <summary>
    /// Allows the repository to restore a persisted SMS with its recorded state.
    /// </summary>
    internal SmsModel()
    {
    }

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

    /// <summary>
    /// Creates a new SMS in the <see cref="SmsStatus.Sending"/> state.
    /// </summary>
    /// <param name="recipient">The recipient of the SMS.</param>
    /// <param name="templateId">The ID of the template used to render the message.</param>
    /// <param name="templateText">The rendered text to send.</param>
    /// <param name="providerName">The name of the provider that will send the SMS.</param>
    /// <returns>The new SMS before the sending attempt.</returns>
    public static SmsModel Create(
        SmsRecipient recipient,
        Guid templateId,
        string templateText,
        string providerName
    )
    {
        var sms = new SmsModel
        {
            Id = Guid.CreateVersion7(),
            Status = SmsStatus.Sending,
            StatusChangedDateUtc = DateTime.UtcNow,
            Recipient = recipient,
            TemplateId = templateId,
            Text = templateText,
            ProviderDataJson = null,
            ProviderName = providerName,
            ProviderSmsId = null,
            ProviderErrorCode = null,
            ProviderErrorMessage = null,
        };
        return sms;
    }

    /// <summary>
    /// Records a failed sending attempt and the available provider error details.
    /// </summary>
    /// <param name="providerErrorCode">The provider error code, if available.</param>
    /// <param name="providerErrorDescription">The provider error description, if available.</param>
    /// <param name="providerSmsId">The provider-assigned SMS ID, if available.</param>
    /// <param name="providerDataJson">The provider response data, if available.</param>
    /// <returns>A copy of the SMS in the <see cref="SmsStatus.SendingError"/> state.</returns>
    /// <exception cref="InvalidSmsStatusTransitionException">
    /// The current status differs from <see cref="SmsStatus.Sending"/>.
    /// </exception>
    public SmsModel ChangeToSendingError(
        string? providerErrorCode,
        string? providerErrorDescription,
        string? providerSmsId,
        JsonObject? providerDataJson
    )
    {
        if (Status is not SmsStatus.Sending)
        {
            throw new InvalidSmsStatusTransitionException(Status, SmsStatus.SendingError);
        }

        var sms = this with
        {
            Status = SmsStatus.SendingError,
            StatusChangedDateUtc = DateTime.UtcNow,
            ProviderErrorCode = providerErrorCode,
            ProviderErrorMessage = providerErrorDescription,
            ProviderSmsId = providerSmsId,
            ProviderDataJson = providerDataJson,
        };
        return sms;
    }

    /// <summary>
    /// Records the provider's acceptance of the SMS.
    /// </summary>
    /// <param name="providerSmsId">The provider-assigned SMS ID, if available.</param>
    /// <param name="providerDataJson">The provider response data, if available.</param>
    /// <returns>A copy of the SMS in the <see cref="SmsStatus.Sended"/> state.</returns>
    /// <exception cref="InvalidSmsStatusTransitionException">
    /// The current status differs from <see cref="SmsStatus.Sending"/>.
    /// </exception>
    public SmsModel ChangeToSended(
        string? providerSmsId,
        JsonObject? providerDataJson
    )
    {
        if (Status is not SmsStatus.Sending)
        {
            throw new InvalidSmsStatusTransitionException(Status, SmsStatus.Sended);
        }

        var sms = this with
        {
            Status = SmsStatus.Sended,
            StatusChangedDateUtc = DateTime.UtcNow,
            ProviderSmsId = providerSmsId,
            ProviderDataJson = providerDataJson,
        };
        return sms;
    }
}
