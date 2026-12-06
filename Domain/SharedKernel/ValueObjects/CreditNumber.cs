using Domain.SharedKernel.ValueObjects.Base;

namespace Domain.SharedKernel.ValueObjects;

/// <summary>
/// Number of credit
/// </summary>
public record class CreditNumber : StringValueObject
{
    private const int MaxLength = 64;

    /// <summary>
    /// Initializes a credit number with its string value.
    /// </summary>
    /// <param name="value">The credit number.</param>
    public CreditNumber(string value)
        : base(value)
    {
    }

    /// <inheritdoc />
    protected override bool IsValidCore => Value.Length <= MaxLength;
}
