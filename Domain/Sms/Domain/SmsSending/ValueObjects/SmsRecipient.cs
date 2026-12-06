namespace Domain.Sms.Domain.SmsSending.ValueObjects;

public record struct SmsRecipient
{
    /// <summary>
    /// ID of recipient
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Phone number of recipient
    /// </summary>
    public required string Phone { get; init; }
}
