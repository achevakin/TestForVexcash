using Domain.SharedKernel.ValueObjects;

namespace Domain.Sms.Domain.SmsSending.ValueObjects;

/// <summary>
/// The customer and phone number recorded as the SMS recipient.
/// </summary>
public record struct SmsRecipient
{
    /// <summary>
    /// ID of recipient
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Phone number of recipient
    /// </summary>
    public required PhoneNumber Phone { get; init; }
}
