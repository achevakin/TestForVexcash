using Domain.SharedKernel.ValueObjects;
using Domain.SharedKernel.ValueObjects.Base;

namespace Domain.Sms.Domain.SmsSending.ValueObjects;

/// <summary>
/// The international phone number or alphanumeric sender name used by MessageBird.
/// </summary>
public sealed record MessageBirdOriginator : StringValueObject
{
    private const int MaxAlphanumericLength = 11;

    /// <summary>
    /// Initializes the MessageBird originator with its underlying string.
    /// </summary>
    /// <param name="value">The sender name or number.</param>
    public MessageBirdOriginator(string value)
        : base(value)
    {
    }

    /// <inheritdoc />
    protected override bool IsValidCore => new PhoneNumber(Value).IsValidAndNotEmpty
        || (Value.Length <= MaxAlphanumericLength && Value.Any(char.IsAsciiLetter) && Value.All(char.IsAsciiLetterOrDigit));
}
