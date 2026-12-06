using Domain.SharedKernel.ValueObjects.Base;

namespace Domain.SharedKernel.ValueObjects;

/// <summary>
/// An international phone number represented by digits, including the country code.
/// </summary>
public sealed record PhoneNumber : StringValueObject
{
    /// <summary>
    /// The maximum number of digits specified by ITU-T E.164.
    /// </summary>
    public const int MaxLength = 15;

    /// <summary>
    /// Initializes a phone number with its string value.
    /// </summary>
    /// <param name="value">The phone number.</param>
    public PhoneNumber(string value)
        : base(value)
    {
    }

    /// <inheritdoc />
    protected override bool IsValidCore => Value.Length is > 0 and <= MaxLength
        && Value[0] is >= '1' and <= '9'
        && !Value.AsSpan().ContainsAnyExceptInRange('0', '9');
}
